"""Migrate ALBASE price snapshots and rebuild the independent SQLite index."""

import argparse
import gzip
import hashlib
import math
import os
from pathlib import Path
import sqlite3
import subprocess
import tempfile


MAGIC = b"ALB-PRICE-1"
NULL = b"\\N"
SUFFIX = ".price.tsv.gz"
BATCH_SIZE = 8192
SCHEMA = Path(__file__).with_name("PriceHistory.sql")

# One source snapshot for counts, headers and rows, including empty backups.
EXPORT_SQL = rb"""
\set ON_ERROR_STOP on
BEGIN ISOLATION LEVEL REPEATABLE READ READ ONLY;
SET LOCAL extra_float_digits = 3;
SET LOCAL DateStyle = 'ISO, YMD';
COPY (
    SELECT h.backupid, h.supplierid, h.backup_date, h.userid, count(p.priceid)
    FROM public.price_backups h LEFT JOIN public.price_backups_prices p USING (backupid)
    GROUP BY h.backupid ORDER BY h.backupid
) TO STDOUT;
\echo --prices--
COPY (
    SELECT backupid, priceid, encode(convert_to(productid, 'UTF8'), 'hex'),
           price_base, price_special, date_price
    FROM public.price_backups_prices ORDER BY backupid, priceid
) TO STDOUT;
COMMIT;
"""


def export_files(directory, database, container):
    psql = ["psql", "-XqAtw", "-d", database, "-f", "-"]
    if container:
        psql = ["docker", "exec", "-i", container, *psql, "-U", "postgres"]
    directory.mkdir(parents=True, exist_ok=True)
    with subprocess.Popen(psql, stdin=subprocess.PIPE, stdout=subprocess.PIPE) as pg:
        try:
            pg.stdin.write(EXPORT_SQL)
            pg.stdin.close()
            headers = []
            for line in pg.stdout:
                if line.rstrip() == b"--prices--":
                    break
                headers.append(line.rstrip(b"\r\n").split(b"\t"))
            else:
                raise ValueError("Missing header result from PostgreSQL")
            created = 0
            for fields in headers:
                snapshot, supplier, day, user, count = fields
                int(supplier)
                if day == NULL:
                    raise ValueError(f"Undated snapshot {snapshot!r}")
                target = directory / f"{int(snapshot)}{SUFFIX}"
                with tempfile.NamedTemporaryFile(dir=directory, delete=False) as tmp:
                    partial = Path(tmp.name)
                try:
                    digest = hashlib.sha256()
                    with gzip.open(partial, "wb", compresslevel=1) as archive:
                        header = b"\t".join([MAGIC, *fields]) + b"\n"
                        archive.write(header)
                        digest.update(header)
                        for _ in range(int(count)):
                            key, separator, row = pg.stdout.readline().partition(b"\t")
                            if not separator or key != snapshot:
                                raise ValueError(f"Source count mismatch for {target.name}")
                            row = row.rstrip(b"\r\n") + b"\n"
                            archive.write(row)
                            digest.update(row)
                        archive.write(b"#" + digest.hexdigest().encode("ascii") + b"\n")
                    with partial.open("rb+") as saved:
                        os.fsync(saved.fileno())
                    # Atomically publish without replacing an earlier copy with the same ID.
                    try:
                        os.link(partial, target)
                        created += 1
                    except FileExistsError:
                        _, existing = read_file(target)
                        if existing != digest.hexdigest():
                            raise ValueError(f"Conflicting snapshot {target.name}")
                finally:
                    partial.unlink(missing_ok=True)
            if pg.stdout.readline() or pg.wait():
                raise ValueError("Unexpected rows or an incomplete PostgreSQL export")
            rows = sum(int(h[-1]) for h in headers)
            print(f"Exported {len(headers)} snapshots, {rows} rows. New files: {created}.")
        finally:
            if pg.poll() is None:
                pg.kill()


def price(value):
    if value == NULL:
        return None
    result = float(value)
    if not math.isfinite(result):
        raise ValueError("Non-finite price cannot be indexed losslessly")
    return result


def read_file(path, stage=None):
    with gzip.open(path, "rb") as stream:
        header = stream.readline()
        magic, snapshot, supplier, day, user, count = header.rstrip(b"\n").split(b"\t")
        if magic != MAGIC or path.name != f"{int(snapshot)}{SUFFIX}" or int(count) < 0:
            raise ValueError(f"Invalid header in {path}")
        digest = hashlib.sha256(header)
        batch = []
        for _ in range(int(count)):
            row = stream.readline()
            if not row or row.startswith(b"#"):
                raise ValueError(f"Missing rows in {path}")
            digest.update(row)
            if stage is not None:
                row_id, code, base, special, price_day = row.rstrip(b"\n").split(b"\t")
                batch.append((int(row_id), bytes.fromhex(code.decode("ascii")).decode("utf8"),
                              price(base), price(special), None if price_day == NULL else price_day.decode("ascii")))
                if len(batch) == BATCH_SIZE:
                    stage(batch)
                    batch.clear()
        if batch:
            stage(batch)
        checksum = digest.hexdigest()
        if stream.readline() != b"#" + checksum.encode("ascii") + b"\n" or stream.read(1):
            raise ValueError(f"Checksum mismatch in {path}")
        return (int(snapshot), int(supplier), day.decode("ascii"), None if user == NULL else int(user),
                int(count)), checksum


def load_file(db, path):
    snapshot = int(path.name.removesuffix(SUFFIX))
    db.execute("BEGIN IMMEDIATE")
    known = db.execute("SELECT sha256 FROM snapshots WHERE snapshot_id=?", (snapshot,)).fetchone()
    if known:
        _, checksum = read_file(path)
        if checksum != known[0]:
            raise ValueError(f"Conflicting published snapshot {snapshot}")
        return False
    db.execute("DELETE FROM staging")

    def stage(batch):
        db.executemany("INSERT INTO staging VALUES (?, ?, ?, ?, ?)", batch)

    header, checksum = read_file(path, stage)
    _, supplier, day, _, expected = header
    db.execute("INSERT INTO snapshots VALUES (?, ?, ?, ?, ?, ?)", (*header, checksum))
    # Archive article IDs are local to the supplier. Keep codes absent from the live catalog.
    db.execute("""
        WITH missing AS (
            SELECT DISTINCT code FROM staging
            EXCEPT SELECT product_code FROM articles WHERE supplier_id=?
        )
        INSERT INTO articles SELECT ?, code, row_number() OVER (ORDER BY code) +
            (SELECT coalesce(max(article_id),0) FROM articles WHERE supplier_id=?) FROM missing
        """, (supplier, supplier, supplier))
    # Drive the join from this snapshot. Scanning staging once per archive article is quadratic.
    inserted = db.execute("""
        INSERT INTO history
        SELECT ?, a.article_id, ?, ?, s.row_id, s.base, s.special, s.price_date
        FROM staging s CROSS JOIN articles a ON a.supplier_id=? AND a.product_code=s.code
        ORDER BY a.article_id, s.row_id
        """, (supplier, day, snapshot, supplier)).rowcount
    if inserted != expected:
        raise ValueError(f"Expected {expected} rows, inserted {inserted} in {path}")
    return True


def load_index(directory, index):
    files = sorted(directory.glob("*" + SUFFIX), key=lambda p: int(p.name.removesuffix(SUFFIX)))
    if not files:
        raise ValueError("No price snapshots found")
    index.parent.mkdir(parents=True, exist_ok=True)
    db = sqlite3.connect(index, timeout=60)
    try:
        version = db.execute("PRAGMA user_version").fetchone()[0]
        if version == 0 and db.execute("SELECT 1 FROM sqlite_schema LIMIT 1").fetchone():
            raise ValueError(f"Existing database without a price archive version: {index}")
        if version not in (0, 1):
            raise ValueError(f"Unsupported index version {version}")
        db.execute("PRAGMA journal_mode=WAL")
        db.execute("PRAGMA synchronous=FULL")
        db.execute("PRAGMA foreign_keys=ON")
        db.execute("PRAGMA cache_size=-262144")
        if version == 0:
            db.executescript("BEGIN IMMEDIATE;\n" + SCHEMA.read_text(encoding="utf8") + "\nCOMMIT;")
        db.execute("CREATE TEMP TABLE staging (row_id INTEGER PRIMARY KEY, code TEXT NOT NULL,"
                   "base REAL, special REAL, price_date TEXT)")
        added = 0
        for path in files:
            with db:
                added += load_file(db, path)
        print(f"Checked {len(files)} snapshots, published {added}.")
    finally:
        db.close()


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    commands = parser.add_subparsers(dest="command", required=True)
    export = commands.add_parser("export")
    export.add_argument("directory", type=Path)
    export.add_argument("--database", required=True)
    export.add_argument("--container", help="Local PostgreSQL container with psql and peer access")
    load = commands.add_parser("load")
    load.add_argument("directory", type=Path)
    load.add_argument("index", type=Path)
    args = parser.parse_args()
    if args.command == "export":
        export_files(args.directory, args.database, args.container)
    else:
        load_index(args.directory, args.index)
