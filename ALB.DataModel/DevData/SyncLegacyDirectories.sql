-- Apply one consistent snapshot to an existing Alb T0. Both databases use the same local cluster.
\set ON_ERROR_STOP on
\set VERBOSITY terse
\if :{?source_db}
\else
\set source_db ''
\endif
\if :{?target_db}
\else
\set target_db ''
\endif
\if :{?source_id}
\else
\set source_id ''
\endif
\if :{?source_user}
\else
\set source_user postgres
\endif
\if :{?journal}
\else
\set journal on
\endif
\if :{?ack_source}
\else
\set ack_source :journal
\endif

SELECT current_database() = :'target_db' AND :'source_db' <> :'target_db'
       AND :'source_db' ~ '^[A-Za-z_][A-Za-z0-9_]*$'
       AND :'source_id' ~* '^[0-9a-f]{8}(-[0-9a-f]{4}){3}-[0-9a-f]{12}$' AS valid_request \gset
\if :valid_request
\else
DO $$ BEGIN RAISE EXCEPTION 'Specify a separate source database, its UUID, and the connected Alb target explicitly.'; END $$;
\endif

BEGIN;
SET LOCAL search_path TO pg_catalog, public;
SET LOCAL TIME ZONE 'UTC';
SET LOCAL lock_timeout = '10s';
SET LOCAL client_min_messages = warning;

-- До первого чтения albase сериализуем применяющие сеансы, иначе старый снимок мог бы перезаписать новый.
DO $$ BEGIN PERFORM pg_advisory_xact_lock(hashtext('alb_directory_sync'), hashtext(current_database())); END $$;
SELECT EXISTS (SELECT 1 FROM albase_directory_t0.load_info
    WHERE source_db = :'source_db' AND target_db = current_database()) AS baseline_matches \gset
\if :baseline_matches
\else
DO $$ BEGIN RAISE EXCEPTION 'The saved T0 belongs to another source or target.'; END $$;
\endif

CREATE SCHEMA IF NOT EXISTS albase_directory_sync;
REVOKE ALL ON SCHEMA albase_directory_sync FROM PUBLIC;
CREATE TABLE IF NOT EXISTS albase_directory_sync.consumer (
    singleton boolean PRIMARY KEY DEFAULT true CHECK (singleton),
    source_id uuid NOT NULL UNIQUE,
    source_db name NOT NULL,
    consumer_id uuid NOT NULL DEFAULT gen_random_uuid()
);
SELECT NOT EXISTS (SELECT 1 FROM albase_directory_sync.consumer) AS first_sync \gset
INSERT INTO albase_directory_sync.consumer (source_id, source_db)
SELECT :'source_id'::uuid, :'source_db' WHERE :'first_sync'::boolean;
SELECT EXISTS (SELECT 1 FROM albase_directory_sync.consumer
               WHERE source_id = :'source_id'::uuid AND source_db = :'source_db') AS consumer_matches \gset
\if :consumer_matches
\else
DO $$ BEGIN RAISE EXCEPTION 'This Alb synchronization state belongs to another source.'; END $$;
\endif

-- Зеркало относится к одному источнику, идентификатор которого зафиксирован в consumer.
CREATE TABLE IF NOT EXISTS albase_directory_sync.current_rows (
    source_schema name NOT NULL,
    source_table name NOT NULL,
    old_id integer NOT NULL,
    payload jsonb NOT NULL,
    PRIMARY KEY (source_schema, source_table, old_id)
);
CREATE TABLE IF NOT EXISTS albase_directory_sync.batches (
    batch_id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    started_at timestamptz NOT NULL,
    applied_at timestamptz,
    mapping_version integer NOT NULL,
    inserts bigint NOT NULL,
    updates bigint NOT NULL,
    deletes bigint NOT NULL,
    source_events bigint NOT NULL
);
CREATE TABLE IF NOT EXISTS albase_directory_sync.row_changes (
    batch_id bigint NOT NULL REFERENCES albase_directory_sync.batches,
    source_schema name NOT NULL,
    source_table name NOT NULL,
    old_id integer NOT NULL,
    before_data jsonb,
    after_data jsonb,
    PRIMARY KEY (batch_id, source_schema, source_table, old_id)
);
CREATE TABLE IF NOT EXISTS albase_directory_sync.applied_events (
    source_id uuid NOT NULL,
    event_id bigint NOT NULL,
    batch_id bigint NOT NULL REFERENCES albase_directory_sync.batches,
    source_tx bigint NOT NULL,
    changed_at timestamptz NOT NULL,
    table_schema name NOT NULL,
    table_name name NOT NULL,
    operation char(1) NOT NULL,
    old_key integer,
    new_key integer,
    before_data jsonb,
    after_data jsonb,
    PRIMARY KEY (source_id, event_id)
);
CREATE INDEX IF NOT EXISTS ix_directory_events_batch ON albase_directory_sync.applied_events(batch_id);

-- Десять наборов читаются с одного FDW-сервера в одной удалённой транзакции.
SELECT clock_timestamp() AS sync_started_at,
       NOT EXISTS (SELECT 1 FROM pg_extension WHERE extname = 'postgres_fdw') AS created_fdw \gset
CREATE EXTENSION IF NOT EXISTS postgres_fdw WITH SCHEMA public;
CREATE SERVER alb_directory_pull FOREIGN DATA WRAPPER postgres_fdw
    OPTIONS (dbname :'source_db', options '-c default_transaction_read_only=on', fetch_size '1000');
CREATE USER MAPPING FOR CURRENT_USER SERVER alb_directory_pull OPTIONS (user :'source_user');
CREATE SCHEMA alb_directory_pull_public;
CREATE SCHEMA alb_directory_pull_deleted;

IMPORT FOREIGN SCHEMA public LIMIT TO (country, region, city, streets, clients, contacts, users)
    FROM SERVER alb_directory_pull INTO alb_directory_pull_public;
IMPORT FOREIGN SCHEMA deleted LIMIT TO (city, clients, contacts)
    FROM SERVER alb_directory_pull INTO alb_directory_pull_deleted;

CREATE TEMP TABLE sync_scope ON COMMIT DROP AS
SELECT * FROM (VALUES
    ('public', 'country', 'countryid', 'country'),
    ('public', 'region', 'regionid', 'region'),
    ('public', 'city', 'cityid', 'city'),
    ('public', 'streets', 'streetid', 'streets'),
    ('public', 'clients', 'clientid', 'clients'),
    ('public', 'contacts', 'contactid', 'contacts'),
    ('public', 'users', 'userid', 'users'),
    ('deleted', 'city', 'cityid', 'deleted_city'),
    ('deleted', 'clients', 'clientid', 'deleted_clients'),
    ('deleted', 'contacts', 'contactid', 'deleted_contacts')
) AS scope(source_schema, source_table, key_name, snapshot_table);
CREATE TEMP TABLE sync_snapshot (LIKE albase_directory_sync.current_rows INCLUDING ALL) ON COMMIT DROP;

\if :first_sync
DO $$
DECLARE
    item record;
BEGIN
    FOR item IN SELECT * FROM sync_scope LOOP
        EXECUTE format('INSERT INTO albase_directory_sync.current_rows SELECT $1, $2, raw.%I, to_jsonb(raw)
                        FROM albase_directory_t0.%I raw', item.key_name, item.snapshot_table)
            USING item.source_schema, item.source_table;
    END LOOP;
END $$;
\endif

CREATE TEMP TABLE sync_raw_users ON COMMIT DROP AS
SELECT userid, user_name, nick, male, e_mail, active, culture,
       first_name1, middle_name1, last_name1, first_name2, middle_name2, last_name2,
       first_name3, middle_name3, last_name3
FROM alb_directory_pull_public.users;

DO $$
DECLARE
    scope_row record;
    temp_name text;
    baseline_table regclass;
    pulled_table regclass;
BEGIN
    FOR scope_row IN SELECT * FROM sync_scope LOOP
        temp_name := 'sync_raw_' || scope_row.snapshot_table;
        IF scope_row.source_table <> 'users' THEN
            EXECUTE format('CREATE TEMP TABLE %I ON COMMIT DROP AS TABLE %I.%I',
                temp_name, 'alb_directory_pull_' || scope_row.source_schema, scope_row.source_table);
        END IF;
        EXECUTE format('ALTER TABLE %I ADD PRIMARY KEY (%I)', temp_name, scope_row.key_name);
        baseline_table := format('albase_directory_t0.%I', scope_row.snapshot_table)::regclass;
        pulled_table := format('pg_temp.%I', temp_name)::regclass;
        IF (SELECT jsonb_object_agg(attname, format_type(atttypid, atttypmod))
            FROM pg_attribute WHERE attrelid = baseline_table AND attnum > 0 AND NOT attisdropped)
           IS DISTINCT FROM
           (SELECT jsonb_object_agg(attname, format_type(atttypid, atttypmod))
            FROM pg_attribute WHERE attrelid = pulled_table AND attnum > 0 AND NOT attisdropped) THEN
            RAISE EXCEPTION 'Source shape changed for %.%. Review the mapping before applying.',
                scope_row.source_schema, scope_row.source_table;
        END IF;

        EXECUTE format('INSERT INTO sync_snapshot SELECT $1, $2, row_data.%I, to_jsonb(row_data)
                        FROM %s row_data', scope_row.key_name, pulled_table)
            USING scope_row.source_schema, scope_row.source_table;
    END LOOP;
END $$;

CREATE TEMP TABLE sync_diff ON COMMIT DROP AS
SELECT COALESCE(old.source_schema, fresh.source_schema) AS source_schema,
       COALESCE(old.source_table, fresh.source_table) AS source_table,
       COALESCE(old.old_id, fresh.old_id) AS old_id,
       old.payload AS before_data, fresh.payload AS after_data
FROM albase_directory_sync.current_rows old
FULL JOIN sync_snapshot fresh USING (source_schema, source_table, old_id)
WHERE old.payload IS DISTINCT FROM fresh.payload;

\if :journal
CREATE SCHEMA alb_directory_pull_journal;
IMPORT FOREIGN SCHEMA alb_directory_journal LIMIT TO (source, events, receipts, capture_scope)
    FROM SERVER alb_directory_pull INTO alb_directory_pull_journal;
SELECT EXISTS (SELECT 1 FROM alb_directory_pull_journal.source WHERE source_id = :'source_id'::uuid)
    AS journal_matches \gset
\if :journal_matches
\else
DO $$ BEGIN RAISE EXCEPTION 'Journal UUID differs from the requested source UUID.'; END $$;
\endif
DO $$
BEGIN
    IF EXISTS (
        SELECT 1 FROM sync_scope expected
        LEFT JOIN alb_directory_pull_journal.capture_scope capture
          ON (capture.schema_name, capture.table_name, capture.key_name) =
             (expected.source_schema, expected.source_table, expected.key_name)
        WHERE capture.enabled IS DISTINCT FROM true
    ) THEN
        RAISE EXCEPTION 'The source journal is not capturing all directory relations.';
    END IF;
END $$;
CREATE TEMP TABLE sync_remote_events ON COMMIT DROP AS TABLE alb_directory_pull_journal.events;
ALTER TABLE sync_remote_events ADD PRIMARY KEY (event_id);

-- Повтор события допустим с тем же payload. Пропажа или пересечение ID указывает на замену истории источника.
DO $$
BEGIN
    IF EXISTS (
        SELECT 1 FROM albase_directory_sync.applied_events applied
        LEFT JOIN sync_remote_events remote USING (event_id)
        WHERE remote.event_id IS NULL
           OR (applied.source_tx, applied.changed_at, applied.table_schema, applied.table_name, applied.operation,
               applied.old_key, applied.new_key, applied.before_data, applied.after_data)
               IS DISTINCT FROM
              (remote.source_tx, remote.changed_at, remote.table_schema, remote.table_name, remote.operation,
               remote.old_key, remote.new_key, remote.before_data, remote.after_data)
    ) THEN
        RAISE EXCEPTION 'Previously applied source events no longer match the source journal.';
    END IF;
END $$;

CREATE TEMP TABLE sync_events ON COMMIT DROP AS
SELECT remote.* FROM sync_remote_events remote
LEFT JOIN albase_directory_sync.applied_events applied USING (event_id)
WHERE applied.event_id IS NULL;
\else
CREATE TEMP TABLE sync_events ON COMMIT DROP AS
SELECT event_id, source_tx, changed_at, table_schema, table_name, operation, old_key, new_key, before_data, after_data
FROM albase_directory_sync.applied_events WHERE false;
\endif

SELECT EXISTS (SELECT 1 FROM sync_diff WHERE source_schema = 'public') AS project_changes,
       (EXISTS (SELECT 1 FROM sync_diff) OR EXISTS (SELECT 1 FROM sync_events)) AS has_batch \gset

\if :project_changes
-- Общий upsert берёт только явные колонки проекции и пропускает строки с теми же значениями.
CREATE FUNCTION pg_temp.upsert_directory_rows(destination regclass, projection regclass, keys text[]) RETURNS void
LANGUAGE plpgsql AS $$
DECLARE
    columns_sql text;
    keys_sql text;
    assignments text;
    stored_values text;
    proposed_values text;
    matching_keys text;
    mismatch boolean;
BEGIN
    SELECT string_agg(quote_ident(attname), ', ' ORDER BY attnum),
           string_agg(format('%I = excluded.%I', attname, attname), ', ' ORDER BY attnum)
               FILTER (WHERE NOT attname = ANY(keys)),
           string_agg(format('stored.%I', attname), ', ' ORDER BY attnum) FILTER (WHERE NOT attname = ANY(keys)),
           string_agg(format('excluded.%I', attname), ', ' ORDER BY attnum) FILTER (WHERE NOT attname = ANY(keys))
    INTO columns_sql, assignments, stored_values, proposed_values
    FROM pg_attribute WHERE attrelid = projection AND attnum > 0 AND NOT attisdropped;
    SELECT string_agg(quote_ident(key_name), ', '),
           string_agg(format('stored.%I = expected.%I', key_name, key_name), ' AND ')
    INTO keys_sql, matching_keys FROM unnest(keys) key_names(key_name);

    EXECUTE format('INSERT INTO %s AS stored (%s) SELECT %s FROM %s
                    ON CONFLICT (%s) DO UPDATE SET %s WHERE (%s) IS DISTINCT FROM (%s)',
                   destination, columns_sql, columns_sql, projection, keys_sql, assignments, stored_values, proposed_values);

    EXECUTE format('SELECT EXISTS (SELECT %s FROM %s EXCEPT ALL SELECT %s FROM %s stored
                        WHERE EXISTS (SELECT 1 FROM %s expected WHERE %s))',
                   columns_sql, projection, columns_sql, destination, projection, matching_keys)
        INTO mismatch;
    IF mismatch THEN
        RAISE EXCEPTION 'Alb projection failed reconciliation for %.', destination;
    END IF;
END $$;

LOCK TABLE "Users", "UserNames", "AddressObjects", "AddressObjectNames", "Countries", "Regions",
    "Cities", "Streets", "Addresses", "AddressTexts", "Clients", "ClientTranslations", "Contacts",
    "ContactTranslations" IN SHARE ROW EXCLUSIVE MODE;

-- Пользователи нужны для авторства. Существующие прикладные профили и Identity-связи сохраняются.
CREATE TEMP TABLE sync_missing_users ON COMMIT DROP AS
SELECT raw.* FROM sync_raw_users raw
LEFT JOIN "Users" profile ON profile."UserIdOld" = raw.userid
WHERE profile."UserId" IS NULL;
INSERT INTO "Users" ("UserIdOld", "UserName", "Nick", "Male", "EMail", "Active", "Culture")
SELECT userid, user_name, nick, male, COALESCE(e_mail, ''), COALESCE(active, false),
       COALESCE(NULLIF(culture, ''), language."Culture")
FROM sync_missing_users CROSS JOIN "Languages" language WHERE language."LanguageId" = 1;
INSERT INTO "UserNames" ("UserId", "LanguageId", "FirstName", "MiddleName", "LastName")
SELECT profile."UserId", names.language_id, COALESCE(names.first_name, ''),
       COALESCE(names.middle_name, ''), COALESCE(names.last_name, '')
FROM sync_missing_users source JOIN "Users" profile ON profile."UserIdOld" = source.userid
CROSS JOIN LATERAL (VALUES
    (1, source.first_name1, source.middle_name1, source.last_name1),
    (2, source.first_name2, source.middle_name2, source.last_name2),
    (3, source.first_name3, source.middle_name3, source.last_name3)
) names(language_id, first_name, middle_name, last_name)
WHERE num_nonnulls(names.first_name, names.middle_name, names.last_name) <> 0;

-- Значения kind совпадают с AddressObjectType в ALB.DataModel.
CREATE TEMP TABLE sync_places ON COMMIT DROP AS
WITH raw(kind, old_id, name_ru, name_en, name_uk) AS (
    SELECT 1, countryid, country1, country2, country3 FROM sync_raw_country
    UNION ALL SELECT 2, regionid, region1, region2, region3 FROM sync_raw_region WHERE regionid <> 0
    UNION ALL SELECT 3, cityid, city1, city2, city3 FROM sync_raw_city
    UNION ALL SELECT 5, streetid, street1, street2, street3 FROM sync_raw_streets
), mapped(kind, old_id, id) AS (
    SELECT 1, "CountryIdOld", "Id" FROM "Countries"
    UNION ALL SELECT 2, "RegionIdOld", "Id" FROM "Regions"
    UNION ALL SELECT 3, "CityIdOld", "Id" FROM "Cities"
    UNION ALL SELECT 5, "StreetIdOld", "Id" FROM "Streets"
)
SELECT raw.*, COALESCE(mapped.id, gen_random_uuid()) AS id
FROM raw LEFT JOIN mapped USING (kind, old_id);
ALTER TABLE sync_places ADD PRIMARY KEY (kind, old_id);

-- У префиксов нет старого ключа. Переиспользуем тот же переводной набор и его GUID.
CREATE TEMP TABLE sync_types ON COMMIT DROP AS
WITH raw(kind, name_ru, name_en, name_uk) AS (
    SELECT DISTINCT 4, COALESCE(prefix, ''), COALESCE(prefix2, ''), COALESCE(prefix3, '') FROM sync_raw_city
    UNION ALL
    SELECT DISTINCT 6, COALESCE(prefix, ''), COALESCE(prefix2, ''), COALESCE(prefix3, '') FROM sync_raw_streets
    WHERE btrim(prefix) <> '' OR btrim(prefix2) <> '' OR btrim(prefix3) <> ''
), existing AS (
    SELECT object."Id", object."ObjectType", ru."Name" AS name_ru, en."Name" AS name_en, uk."Name" AS name_uk
    FROM "AddressObjects" object
    JOIN "AddressObjectNames" ru ON ru."AddressObjectId" = object."Id" AND ru."LanguageId" = 1
    JOIN "AddressObjectNames" en ON en."AddressObjectId" = object."Id" AND en."LanguageId" = 2
    JOIN "AddressObjectNames" uk ON uk."AddressObjectId" = object."Id" AND uk."LanguageId" = 3
    WHERE object."ObjectType" IN (4, 6)
)
SELECT raw.*, COALESCE(mapped."Id", gen_random_uuid()) AS id
FROM raw LEFT JOIN LATERAL (
    SELECT "Id" FROM existing
    WHERE ("ObjectType", name_ru, name_en, name_uk) = (raw.kind, raw.name_ru, raw.name_en, raw.name_uk)
    ORDER BY "Id" LIMIT 1
) mapped ON true;
ALTER TABLE sync_types ADD PRIMARY KEY (kind, name_ru, name_en, name_uk);

CREATE TEMP TABLE sync_objects ON COMMIT DROP AS
SELECT place.id AS "Id", place.kind AS "ObjectType", false AS "IsDeleted",
       COALESCE(existing."AuthorId", load_info.import_author_id) AS "AuthorId",
       COALESCE(existing."OwnerId", load_info.import_author_id) AS "OwnerId"
FROM (SELECT id, kind FROM sync_places UNION ALL SELECT id, kind FROM sync_types) place
CROSS JOIN albase_directory_t0.load_info
LEFT JOIN "AddressObjects" existing ON existing."Id" = place.id;

CREATE TEMP TABLE sync_place_names ON COMMIT DROP AS
SELECT COALESCE(existing."Id", gen_random_uuid()) AS "Id", place.id AS "AddressObjectId",
       entry.language_id AS "LanguageId", COALESCE(entry.name, '') AS "Name"
FROM (
    SELECT id, name_ru, name_en, name_uk FROM sync_places
    UNION ALL SELECT id, name_ru, name_en, name_uk FROM sync_types
) place
CROSS JOIN LATERAL (VALUES (1, place.name_ru), (2, place.name_en), (3, place.name_uk)) entry(language_id, name)
LEFT JOIN "AddressObjectNames" existing ON existing."AddressObjectId" = place.id AND existing."LanguageId" = entry.language_id;

CREATE TEMP TABLE sync_countries ON COMMIT DROP AS
SELECT place.id AS "Id", raw.countryid AS "CountryIdOld", raw.country_short::varchar AS "CountryShort", raw.phone_code AS "PhoneCode"
FROM sync_raw_country raw JOIN sync_places place ON place.kind = 1 AND place.old_id = raw.countryid;
CREATE TEMP TABLE sync_regions ON COMMIT DROP AS
SELECT place.id AS "Id", raw.regionid AS "RegionIdOld", country."Id" AS "CountryId"
FROM sync_raw_region raw JOIN sync_places place ON place.kind = 2 AND place.old_id = raw.regionid
LEFT JOIN sync_countries country ON country."CountryIdOld" = raw.countryid;

-- Страна города без региона выводится только из единственной известной страны связанных клиентов.
CREATE TEMP TABLE sync_cities ON COMMIT DROP AS
WITH city_country AS (
    SELECT client.cityid, min(client.countryid) AS countryid
    FROM sync_raw_clients client JOIN sync_countries country ON country."CountryIdOld" = NULLIF(client.countryid, 0)
    GROUP BY client.cityid HAVING count(DISTINCT client.countryid) = 1
)
SELECT place.id AS "Id", raw.cityid AS "CityIdOld", region."Id" AS "RegionId",
       COALESCE(region."CountryId", country."Id") AS "CountryId", raw.zipcode AS "Zipcode",
       raw.phone_code AS "PhoneCode", kind.id AS "CityTypeId"
FROM sync_raw_city raw JOIN sync_places place ON place.kind = 3 AND place.old_id = raw.cityid
LEFT JOIN sync_regions region ON region."RegionIdOld" = NULLIF(raw.regionid, 0)
LEFT JOIN city_country guessed ON guessed.cityid = raw.cityid
LEFT JOIN sync_countries country ON country."CountryIdOld" = guessed.countryid
JOIN sync_types kind ON kind.kind = 4
    AND (kind.name_ru, kind.name_en, kind.name_uk) = (COALESCE(raw.prefix, ''), COALESCE(raw.prefix2, ''), COALESCE(raw.prefix3, ''));
CREATE TEMP TABLE sync_streets ON COMMIT DROP AS
SELECT place.id AS "Id", raw.streetid AS "StreetIdOld", city."Id" AS "CityId", kind.id AS "StreetTypeId"
FROM sync_raw_streets raw JOIN sync_places place ON place.kind = 5 AND place.old_id = raw.streetid
LEFT JOIN sync_cities city ON city."CityIdOld" = raw.cityid
LEFT JOIN sync_types kind ON kind.kind = 6
    AND (kind.name_ru, kind.name_en, kind.name_uk) = (COALESCE(raw.prefix, ''), COALESCE(raw.prefix2, ''), COALESCE(raw.prefix3, ''));

CREATE TEMP TABLE sync_client_keys ON COMMIT DROP AS
SELECT raw.clientid, COALESCE(existing."Id", gen_random_uuid()) AS id,
       COALESCE(existing."AddressId", gen_random_uuid()) AS address_id
FROM sync_raw_clients raw LEFT JOIN "Clients" existing ON existing."ClientIdOld" = raw.clientid;
ALTER TABLE sync_client_keys ADD PRIMARY KEY (clientid);
CREATE TEMP TABLE sync_contact_keys ON COMMIT DROP AS
SELECT raw.contactid, COALESCE(existing."Id", gen_random_uuid()) AS id
FROM sync_raw_contacts raw LEFT JOIN "Contacts" existing ON existing."ContactIdOld" = raw.contactid;
ALTER TABLE sync_contact_keys ADD PRIMARY KEY (contactid);

DO $$
BEGIN
    IF EXISTS (SELECT 1 FROM sync_regions WHERE "CountryId" IS NULL)
        OR EXISTS (SELECT 1 FROM sync_streets WHERE "CityId" IS NULL)
        OR EXISTS (SELECT 1 FROM sync_raw_contacts raw LEFT JOIN sync_client_keys client ON client.clientid = raw.clientid
                   WHERE client.id IS NULL)
        OR EXISTS (SELECT 1 FROM sync_raw_clients raw LEFT JOIN sync_client_keys parent ON parent.clientid = NULLIF(raw.parentid, 0)
                   WHERE NULLIF(raw.parentid, 0) IS NOT NULL AND parent.id IS NULL) THEN
        RAISE EXCEPTION 'The source snapshot contains a missing required country, city, client, or parent.';
    END IF;
END $$;

CREATE TEMP TABLE sync_addresses ON COMMIT DROP AS
SELECT mapped.address_id AS "Id",
       CASE WHEN city."Id" IS NULL THEN COALESCE(region."CountryId", country."Id") ELSE city."CountryId" END AS "CountryId",
       CASE WHEN city."Id" IS NULL THEN region."Id" ELSE city."RegionId" END AS "RegionId",
       city."Id" AS "CityId", street."Id" AS "StreetId",
       COALESCE(raw.house, '') AS "House", COALESCE(raw.zipcode, '') AS "ZipCode"
FROM sync_raw_clients raw JOIN sync_client_keys mapped USING (clientid)
LEFT JOIN sync_streets street ON street."StreetIdOld" = NULLIF(raw.streetid, 0)
LEFT JOIN sync_cities direct_city ON direct_city."CityIdOld" = NULLIF(raw.cityid, 0)
LEFT JOIN sync_cities city ON city."Id" = COALESCE(street."CityId", direct_city."Id")
LEFT JOIN sync_regions region ON region."RegionIdOld" = NULLIF(raw.regionid, 0)
LEFT JOIN sync_countries country ON country."CountryIdOld" = NULLIF(raw.countryid, 0);

-- Составные FK проверяются после каждого оператора. Освобождаем только ссылки в меняющейся цепочке.
CREATE TEMP TABLE sync_moved_regions ON COMMIT DROP AS
SELECT projected."Id", projected."CountryId"
FROM sync_regions projected JOIN "Regions" existing USING ("Id")
WHERE existing."CountryId" IS DISTINCT FROM projected."CountryId";
CREATE TEMP TABLE sync_other_cities ON COMMIT DROP AS
SELECT city."Id", city."RegionId", moved."CountryId"
FROM "Cities" city JOIN sync_moved_regions moved ON moved."Id" = city."RegionId"
WHERE NOT EXISTS (SELECT 1 FROM sync_cities incoming WHERE incoming."Id" = city."Id");
CREATE TEMP TABLE sync_moved_cities ON COMMIT DROP AS
SELECT incoming."Id" FROM sync_cities incoming JOIN "Cities" existing USING ("Id")
WHERE (existing."CountryId", existing."RegionId") IS DISTINCT FROM (incoming."CountryId", incoming."RegionId")
UNION ALL SELECT "Id" FROM sync_other_cities;
CREATE TEMP TABLE sync_moved_streets ON COMMIT DROP AS
SELECT incoming."Id" FROM sync_streets incoming JOIN "Streets" existing USING ("Id")
WHERE existing."CityId" IS DISTINCT FROM incoming."CityId";

CREATE TEMP TABLE sync_detached_addresses ON COMMIT DROP AS
SELECT "Id", "CountryId", "RegionId", "CityId", "StreetId"
FROM "Addresses"
WHERE "RegionId" IN (SELECT "Id" FROM sync_moved_regions)
   OR "CityId" IN (SELECT "Id" FROM sync_moved_cities)
   OR "StreetId" IN (SELECT "Id" FROM sync_moved_streets);

UPDATE "Addresses" stored SET "CountryId" = NULL, "RegionId" = NULL, "CityId" = NULL, "StreetId" = NULL
FROM sync_detached_addresses saved WHERE stored."Id" = saved."Id";
UPDATE "Cities" stored SET "RegionId" = NULL
FROM sync_moved_regions moved WHERE stored."RegionId" = moved."Id";

DO $$
BEGIN
    PERFORM pg_temp.upsert_directory_rows('"AddressObjects"', 'pg_temp.sync_objects', ARRAY['Id']);
    PERFORM pg_temp.upsert_directory_rows('"AddressObjectNames"', 'pg_temp.sync_place_names', ARRAY['AddressObjectId', 'LanguageId']);
    PERFORM pg_temp.upsert_directory_rows('"Countries"', 'pg_temp.sync_countries', ARRAY['Id']);
    PERFORM pg_temp.upsert_directory_rows('"Regions"', 'pg_temp.sync_regions', ARRAY['Id']);
    PERFORM pg_temp.upsert_directory_rows('"Cities"', 'pg_temp.sync_cities', ARRAY['Id']);
    PERFORM pg_temp.upsert_directory_rows('"Streets"', 'pg_temp.sync_streets', ARRAY['Id']);
    PERFORM pg_temp.upsert_directory_rows('"Addresses"', 'pg_temp.sync_addresses', ARRAY['Id']);
END $$;

-- Архивные и собственные записи ALB сохраняют ближайшую ссылку при движении географии.
UPDATE "Cities" stored SET "RegionId" = other."RegionId", "CountryId" = other."CountryId"
FROM sync_other_cities other WHERE stored."Id" = other."Id";
UPDATE "Addresses" stored
SET "CountryId" = CASE WHEN city."Id" IS NOT NULL THEN city."CountryId" ELSE COALESCE(region."CountryId", saved."CountryId") END,
    "RegionId" = CASE WHEN city."Id" IS NOT NULL THEN city."RegionId" ELSE saved."RegionId" END,
    "CityId" = city."Id", "StreetId" = saved."StreetId"
FROM sync_detached_addresses saved
LEFT JOIN "Streets" street ON street."Id" = saved."StreetId"
LEFT JOIN "Cities" city ON city."Id" = COALESCE(street."CityId", saved."CityId")
LEFT JOIN "Regions" region ON region."Id" = saved."RegionId"
WHERE stored."Id" = saved."Id" AND NOT EXISTS (SELECT 1 FROM sync_addresses incoming WHERE incoming."Id" = saved."Id");

CREATE TEMP TABLE sync_clients ON COMMIT DROP AS
SELECT mapped.id AS "Id", raw.clientid AS "ClientIdOld", mapped.address_id AS "AddressId",
       parent.id AS "ParentId", NOT raw.use_address_ur AS "UsePrimaryAddressAsLegal",
       raw.langid AS "PreferredLanguageId", raw.code AS "Code", raw.edrpou AS "RegistrationNumber",
       raw.vat_number AS "VatNumber", raw.tax_number AS "TaxNumber", raw.country_phone AS "CountryPhoneCode",
       raw.area_phone AS "AreaPhoneCode", raw.phone AS "Phone", raw.phone2 AS "AlternatePhone", raw.fax AS "Fax",
       raw.fax2 AS "AlternateFax", raw.e_mail AS "Email", raw.www AS "Website", raw.notes AS "Notes",
       raw.flag_vip AS "IsVip", raw.flag_black AS "IsBlacklisted", raw.flag_supplier AS "IsSupplier",
       raw.flag_dealer AS "IsDealer", raw.is_competitor AS "IsCompetitor", raw.blocked AS "IsBlocked",
       raw.iso17025 AS "IsIso17025", raw.not_sanctions AS "IsSanctionsChecked",
       COALESCE(author."UserId", load_info.import_author_id) AS "AuthorId",
       COALESCE(editor."UserId", author."UserId", load_info.import_author_id) AS "OwnerId",
       COALESCE(raw.create_date::timestamp AT TIME ZONE 'UTC', existing."CreateTime", transaction_timestamp()) AS "CreateTime",
       COALESCE(COALESCE(raw.modify_date, raw.create_date)::timestamp AT TIME ZONE 'UTC', existing."ModifyTime", transaction_timestamp()) AS "ModifyTime",
       false AS "IsDeleted"
FROM sync_raw_clients raw JOIN sync_client_keys mapped USING (clientid)
LEFT JOIN sync_client_keys parent ON parent.clientid = NULLIF(raw.parentid, 0)
LEFT JOIN "Clients" existing ON existing."Id" = mapped.id
CROSS JOIN albase_directory_t0.load_info
LEFT JOIN "Users" author ON author."UserIdOld" = raw.authorid
LEFT JOIN "Users" editor ON editor."UserIdOld" = raw.modifyed;

CREATE TEMP TABLE sync_contacts ON COMMIT DROP AS
SELECT mapped.id AS "Id", raw.contactid AS "ContactIdOld", client.id AS "ClientId",
       raw.langid AS "PreferredLanguageId", NULLIF(raw.print_langid, 0) AS "PrintLanguageId",
       raw.department AS "Department", raw.e_mail AS "Email", raw.phone1 AS "Phone", raw.phone2 AS "AlternatePhone",
       raw.mobile_phone AS "MobilePhone", raw.mobile_phone2 AS "AlternateMobilePhone", raw.home_phone AS "HomePhone",
       raw.fax1 AS "Fax", raw.fax2 AS "AlternateFax", raw.birsday AS "BirthDate", raw.notes AS "Notes",
       raw.black_list AS "IsBlacklisted", COALESCE(author."UserId", load_info.import_author_id) AS "AuthorId",
       COALESCE(editor."UserId", author."UserId", load_info.import_author_id) AS "OwnerId",
       COALESCE(raw.create_date::timestamp AT TIME ZONE 'UTC', existing."CreateTime", transaction_timestamp()) AS "CreateTime",
       COALESCE(COALESCE(raw.modify_date, raw.create_date)::timestamp AT TIME ZONE 'UTC', existing."ModifyTime", transaction_timestamp()) AS "ModifyTime",
       false AS "IsDeleted"
FROM sync_raw_contacts raw JOIN sync_contact_keys mapped USING (contactid)
JOIN sync_client_keys client USING (clientid)
LEFT JOIN "Contacts" existing ON existing."Id" = mapped.id
CROSS JOIN albase_directory_t0.load_info
LEFT JOIN "Users" author ON author."UserIdOld" = raw.authorid
LEFT JOIN "Users" editor ON editor."UserIdOld" = raw.modifyed;

CREATE TEMP TABLE sync_address_texts ON COMMIT DROP AS
SELECT mapped.address_id AS "AddressId", entry.language_id AS "LanguageId", entry.address AS "Text"
FROM sync_raw_clients raw JOIN sync_client_keys mapped USING (clientid)
CROSS JOIN LATERAL (VALUES (1, raw.address1), (2, raw.address2), (3, raw.address3)) entry(language_id, address)
WHERE entry.address IS NOT NULL;

CREATE TEMP TABLE sync_client_translations ON COMMIT DROP AS
SELECT mapped.id AS "ClientId", entry.language_id AS "LanguageId", entry.name AS "Name",
       entry.extended_name AS "ExtendedName", entry.legal_address AS "LegalAddress"
FROM sync_raw_clients raw JOIN sync_client_keys mapped USING (clientid)
CROSS JOIN LATERAL (VALUES
    (1, raw.client_name1, NULL::text, raw.address_ur1),
    (2, raw.client_name2, NULL::text, raw.address_ur2),
    (3, raw.client_name3, raw.client_name3_lng, raw.address_ur3)
) entry(language_id, name, extended_name, legal_address)
WHERE num_nonnulls(entry.name, entry.extended_name, entry.legal_address) <> 0;

CREATE TEMP TABLE sync_contact_translations ON COMMIT DROP AS
SELECT mapped.id AS "ContactId", entry.language_id AS "LanguageId", entry.salutation AS "Salutation",
       entry.first_name AS "FirstName", entry.middle_name AS "MiddleName", entry.last_name AS "LastName",
       entry.job_title AS "JobTitle"
FROM sync_raw_contacts raw JOIN sync_contact_keys mapped USING (contactid)
CROSS JOIN LATERAL (VALUES
    (1, raw.prefix, raw.first_name, raw.middle_name, raw.last_name, raw.person),
    (2, raw.prefix_eng, raw.first_name_eng, raw.middle_name_eng, raw.last_name_eng, raw.person_eng),
    (3, raw.prefix_ukr, raw.first_name_ukr, raw.middle_name_ukr, raw.last_name_ukr, raw.person_ukr)
) entry(language_id, salutation, first_name, middle_name, last_name, job_title)
WHERE num_nonnulls(entry.salutation, entry.first_name, entry.middle_name, entry.last_name, entry.job_title) <> 0;

DO $$
BEGIN
    PERFORM pg_temp.upsert_directory_rows('"Clients"', 'pg_temp.sync_clients', ARRAY['Id']);
    PERFORM pg_temp.upsert_directory_rows('"Contacts"', 'pg_temp.sync_contacts', ARRAY['Id']);
    PERFORM pg_temp.upsert_directory_rows('"AddressTexts"', 'pg_temp.sync_address_texts', ARRAY['AddressId', 'LanguageId']);
    PERFORM pg_temp.upsert_directory_rows('"ClientTranslations"', 'pg_temp.sync_client_translations', ARRAY['ClientId', 'LanguageId']);
    PERFORM pg_temp.upsert_directory_rows('"ContactTranslations"', 'pg_temp.sync_contact_translations', ARRAY['ContactId', 'LanguageId']);
END $$;

-- Сверяем исчезнувшие варианты языков ALBASE у действующих карточек. Переводы других языков и история остаются.
DELETE FROM "AddressTexts" stored USING sync_client_keys live
WHERE stored."AddressId" = live.address_id AND stored."LanguageId" IN (1, 2, 3)
  AND NOT EXISTS (SELECT 1 FROM sync_address_texts incoming
                  WHERE (incoming."AddressId", incoming."LanguageId") = (stored."AddressId", stored."LanguageId"));
DELETE FROM "ClientTranslations" stored USING sync_client_keys live
WHERE stored."ClientId" = live.id AND stored."LanguageId" IN (1, 2, 3)
  AND NOT EXISTS (SELECT 1 FROM sync_client_translations incoming
                  WHERE (incoming."ClientId", incoming."LanguageId") = (stored."ClientId", stored."LanguageId"));
DELETE FROM "ContactTranslations" stored USING sync_contact_keys live
WHERE stored."ContactId" = live.id AND stored."LanguageId" IN (1, 2, 3)
  AND NOT EXISTS (SELECT 1 FROM sync_contact_translations incoming
                  WHERE (incoming."ContactId", incoming."LanguageId") = (stored."ContactId", stored."LanguageId"));

UPDATE "Contacts" stored SET "IsDeleted" = true, "ModifyTime" = transaction_timestamp()
FROM sync_diff diff WHERE diff.source_schema = 'public' AND diff.source_table = 'contacts'
  AND diff.after_data IS NULL AND stored."ContactIdOld" = diff.old_id AND NOT stored."IsDeleted";
UPDATE "Clients" stored SET "IsDeleted" = true, "ModifyTime" = transaction_timestamp()
FROM sync_diff diff WHERE diff.source_schema = 'public' AND diff.source_table = 'clients'
  AND diff.after_data IS NULL AND stored."ClientIdOld" = diff.old_id AND NOT stored."IsDeleted";

WITH place_ids(source_table, old_id, id) AS (
    SELECT 'country', "CountryIdOld", "Id" FROM "Countries"
    UNION ALL SELECT 'region', "RegionIdOld", "Id" FROM "Regions"
    UNION ALL SELECT 'city', "CityIdOld", "Id" FROM "Cities"
    UNION ALL SELECT 'streets', "StreetIdOld", "Id" FROM "Streets"
)
UPDATE "AddressObjects" stored SET "IsDeleted" = diff.after_data IS NULL, "ModifyTime" = transaction_timestamp()
FROM place_ids place JOIN sync_diff diff USING (source_table, old_id)
WHERE diff.source_schema = 'public' AND stored."Id" = place.id;
\endif

\if :has_batch
INSERT INTO albase_directory_sync.batches (started_at, applied_at, mapping_version, inserts, updates, deletes, source_events)
SELECT :'sync_started_at'::timestamptz, clock_timestamp(), 1,
       count(*) FILTER (WHERE before_data IS NULL),
       count(*) FILTER (WHERE before_data IS NOT NULL AND after_data IS NOT NULL),
       count(*) FILTER (WHERE after_data IS NULL),
       (SELECT count(*) FROM sync_events)
FROM sync_diff RETURNING batch_id \gset

INSERT INTO albase_directory_sync.row_changes
SELECT :batch_id, source_schema, source_table, old_id, before_data, after_data FROM sync_diff;
INSERT INTO albase_directory_sync.applied_events
SELECT :'source_id'::uuid, event_id, :batch_id, source_tx, changed_at, table_schema, table_name,
       operation, old_key, new_key, before_data, after_data
FROM sync_events;

DELETE FROM albase_directory_sync.current_rows mirror
USING sync_diff diff
WHERE (mirror.source_schema, mirror.source_table, mirror.old_id) = (diff.source_schema, diff.source_table, diff.old_id)
  AND diff.after_data IS NULL;
INSERT INTO albase_directory_sync.current_rows SELECT source_schema, source_table, old_id, after_data
FROM sync_diff WHERE after_data IS NOT NULL
ON CONFLICT (source_schema, source_table, old_id) DO UPDATE SET payload = EXCLUDED.payload;

DO $$
BEGIN
    IF EXISTS (
        (TABLE sync_snapshot EXCEPT ALL TABLE albase_directory_sync.current_rows)
        UNION ALL (TABLE albase_directory_sync.current_rows EXCEPT ALL TABLE sync_snapshot)
    ) THEN
        RAISE EXCEPTION 'The Alb mirror does not match the consistent source snapshot.';
    END IF;
END $$;

SELECT batch_id, inserts, updates, deletes, source_events FROM albase_directory_sync.batches WHERE batch_id = :batch_id;
\else
\echo No new directory changes or source events.
\endif

\if :journal
SELECT c.consumer_id, COALESCE(array_agg(e.event_id ORDER BY e.event_id) FILTER (WHERE e.event_id IS NOT NULL
                  AND r.event_id IS NULL), '{}'::bigint[])::text AS receipt_ids,
       :'ack_source'::boolean AND count(e.event_id) FILTER (WHERE r.event_id IS NULL) > 0 AS send_receipts
FROM albase_directory_sync.consumer c
LEFT JOIN albase_directory_sync.applied_events e ON e.source_id = c.source_id
LEFT JOIN alb_directory_pull_journal.receipts r ON r.consumer_id = c.consumer_id AND r.event_id = e.event_id
GROUP BY c.consumer_id \gset
DROP FOREIGN TABLE alb_directory_pull_journal.source, alb_directory_pull_journal.events,
    alb_directory_pull_journal.receipts, alb_directory_pull_journal.capture_scope;
DROP SCHEMA alb_directory_pull_journal;
\else
\set send_receipts off
\endif

DROP FOREIGN TABLE alb_directory_pull_public.country, alb_directory_pull_public.region, alb_directory_pull_public.city,
    alb_directory_pull_public.streets, alb_directory_pull_public.clients, alb_directory_pull_public.contacts,
    alb_directory_pull_public.users, alb_directory_pull_deleted.city, alb_directory_pull_deleted.clients,
    alb_directory_pull_deleted.contacts;
DROP SCHEMA alb_directory_pull_public, alb_directory_pull_deleted;
DROP USER MAPPING FOR CURRENT_USER SERVER alb_directory_pull;
DROP SERVER alb_directory_pull;
\if :created_fdw
DROP EXTENSION postgres_fdw;
\endif
COMMIT;

\if :send_receipts
-- Отдельная сессия отправляет только подтверждения пакетов, уже сохранённых в Alb.
-- При обрыве связи следующий запуск допишет недостающие квитанции даже без нового пакета.
\connect :source_db
BEGIN;
SET LOCAL lock_timeout = '10s';
SELECT EXISTS (SELECT 1 FROM alb_directory_journal.source WHERE source_id = :'source_id'::uuid) AS journal_matches \gset
\if :journal_matches
\else
DO $$ BEGIN RAISE EXCEPTION 'Source UUID changed before acknowledging the committed Alb batch.'; END $$;
\endif
LOCK TABLE alb_directory_journal.receipts IN SHARE ROW EXCLUSIVE MODE;
INSERT INTO alb_directory_journal.receipts (consumer_id, event_id)
SELECT :'consumer_id'::uuid, due.event_id FROM unnest(:'receipt_ids'::bigint[]) due(event_id)
WHERE NOT EXISTS (SELECT 1 FROM alb_directory_journal.receipts r
                  WHERE r.consumer_id = :'consumer_id'::uuid AND r.event_id = due.event_id);
COMMIT;
\endif
