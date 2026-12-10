-- Version 1 of the SQLite search index. Dates are ISO calendar dates.
CREATE TABLE snapshots (
    snapshot_id INTEGER PRIMARY KEY,
    supplier_id INTEGER NOT NULL,
    snapshot_date TEXT NOT NULL,
    user_id INTEGER,
    row_count INTEGER NOT NULL CHECK (row_count >= 0),
    sha256 TEXT NOT NULL,
    UNIQUE (supplier_id, snapshot_date, snapshot_id)
);
CREATE TABLE articles (
    supplier_id INTEGER NOT NULL,
    product_code TEXT NOT NULL,
    article_id INTEGER NOT NULL,
    PRIMARY KEY (supplier_id, product_code),
    UNIQUE (supplier_id, article_id)
) WITHOUT ROWID;
CREATE TABLE history (
    supplier_id INTEGER NOT NULL,
    article_id INTEGER NOT NULL,
    snapshot_date TEXT NOT NULL,
    snapshot_id INTEGER NOT NULL,
    source_row_id INTEGER NOT NULL,
    base_price REAL,
    special_price REAL,
    price_date TEXT,
    PRIMARY KEY (supplier_id, article_id, snapshot_date, snapshot_id, source_row_id),
    FOREIGN KEY (supplier_id, article_id) REFERENCES articles (supplier_id, article_id),
    FOREIGN KEY (supplier_id, snapshot_date, snapshot_id)
        REFERENCES snapshots (supplier_id, snapshot_date, snapshot_id)
) WITHOUT ROWID;
PRAGMA user_version = 1;
