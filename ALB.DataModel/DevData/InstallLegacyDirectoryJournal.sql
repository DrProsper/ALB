-- Install before the working T0. For a test, connect to the isolated source copy.
\set ON_ERROR_STOP on
\if :{?source_db}
\else
\set source_db ''
\endif
\if :{?source_id}
\else
\set source_id ''
\endif
SELECT current_database() = :'source_db' AND :'source_id' ~* '^[0-9a-f]{8}(-[0-9a-f]{4}){3}-[0-9a-f]{12}$' AS valid_request \gset
\if :valid_request
\else
DO $$ BEGIN RAISE EXCEPTION 'Specify this source database and its UUID explicitly.'; END $$;
\endif

BEGIN;
SET LOCAL search_path TO pg_catalog, public;
SET LOCAL lock_timeout = '10s';
DO $$ BEGIN PERFORM pg_advisory_xact_lock(hashtext('alb_directory_journal'), hashtext(current_database())); END $$;

CREATE SCHEMA IF NOT EXISTS alb_directory_journal;
REVOKE ALL ON SCHEMA alb_directory_journal FROM PUBLIC;

CREATE TABLE IF NOT EXISTS alb_directory_journal.source (
    singleton boolean PRIMARY KEY DEFAULT true CHECK (singleton),
    source_id uuid NOT NULL UNIQUE,
    installed_at timestamptz NOT NULL DEFAULT clock_timestamp()
);
INSERT INTO alb_directory_journal.source (source_id)
SELECT :'source_id'::uuid
WHERE NOT EXISTS (SELECT 1 FROM alb_directory_journal.source);

SELECT EXISTS (SELECT 1 FROM alb_directory_journal.source WHERE source_id = :'source_id'::uuid) AS expected_source \gset
\if :expected_source
\else
DO $$ BEGIN RAISE EXCEPTION 'The existing journal belongs to a different source UUID.'; END $$;
\endif

CREATE TABLE IF NOT EXISTS alb_directory_journal.events (
    event_id bigserial PRIMARY KEY,
    source_tx bigint NOT NULL,
    changed_at timestamptz NOT NULL,
    table_schema name NOT NULL,
    table_name name NOT NULL,
    operation char(1) NOT NULL CHECK (operation IN ('I', 'U', 'D', 'T')),
    old_key integer,
    new_key integer,
    before_data jsonb,
    after_data jsonb
);
CREATE TABLE IF NOT EXISTS alb_directory_journal.receipts (
    consumer_id uuid NOT NULL,
    event_id bigint NOT NULL REFERENCES alb_directory_journal.events(event_id),
    acknowledged_at timestamptz NOT NULL DEFAULT clock_timestamp(),
    PRIMARY KEY (consumer_id, event_id)
);

CREATE OR REPLACE FUNCTION alb_directory_journal.public_payload(relation name, data json) RETURNS jsonb
LANGUAGE sql IMMUTABLE STRICT SET search_path = pg_catalog, alb_directory_journal AS $$
    SELECT CASE WHEN relation = 'users'
        THEN (SELECT json_object_agg(field.key, field.value)::jsonb FROM json_each(data) field
              WHERE field.key IN ('userid', 'user_name', 'nick', 'male', 'e_mail', 'active', 'culture',
                                  'first_name1', 'middle_name1', 'last_name1', 'first_name2', 'middle_name2', 'last_name2',
                                  'first_name3', 'middle_name3', 'last_name3'))
        ELSE data::jsonb END
$$;

CREATE OR REPLACE FUNCTION alb_directory_journal.capture_row() RETURNS trigger
LANGUAGE plpgsql SECURITY DEFINER SET search_path = pg_catalog, alb_directory_journal AS $$
DECLARE
    before_row jsonb;
    after_row jsonb;
BEGIN
    IF TG_OP <> 'INSERT' THEN
        before_row := public_payload(TG_TABLE_NAME, row_to_json(OLD));
    END IF;
    IF TG_OP <> 'DELETE' THEN
        after_row := public_payload(TG_TABLE_NAME, row_to_json(NEW));
    END IF;
    IF before_row IS DISTINCT FROM after_row THEN
        INSERT INTO events (source_tx, changed_at, table_schema, table_name, operation, old_key, new_key, before_data, after_data)
        VALUES (txid_current(), clock_timestamp(), TG_TABLE_SCHEMA, TG_TABLE_NAME, left(TG_OP, 1),
                (before_row ->> TG_ARGV[0])::integer, (after_row ->> TG_ARGV[0])::integer, before_row, after_row);
    END IF;
    RETURN NULL;
END $$;

CREATE OR REPLACE FUNCTION alb_directory_journal.capture_truncate() RETURNS trigger
LANGUAGE plpgsql SECURITY DEFINER SET search_path = pg_catalog, alb_directory_journal AS $$
BEGIN
    -- Сохраняем версии до TRUNCATE, даже если между двумя опросами строки были добавлены и очищены.
    EXECUTE format(
        'INSERT INTO events (source_tx, changed_at, table_schema, table_name, operation, old_key, before_data)
         SELECT txid_current(), clock_timestamp(), $1, $2, ''D'', row_data.%I,
                public_payload($2, row_to_json(row_data))
         FROM %I.%I row_data', TG_ARGV[0], TG_TABLE_SCHEMA, TG_TABLE_NAME)
    USING TG_TABLE_SCHEMA, TG_TABLE_NAME;
    INSERT INTO events (source_tx, changed_at, table_schema, table_name, operation)
    VALUES (txid_current(), clock_timestamp(), TG_TABLE_SCHEMA, TG_TABLE_NAME, 'T');
    RETURN NULL;
END $$;

CREATE OR REPLACE VIEW alb_directory_journal.capture_scope AS
SELECT fields.*,
       (SELECT count(*) FROM pg_trigger
        WHERE tgrelid = format('%I.%I', fields.schema_name, fields.table_name)::regclass AND tgenabled = 'A'
        AND ((tgname = 'alb_directory_row' AND tgfoid = 'alb_directory_journal.capture_row()'::regprocedure)
          OR (tgname = 'alb_directory_truncate' AND tgfoid = 'alb_directory_journal.capture_truncate()'::regprocedure))) = 2 AS enabled
FROM (VALUES
    ('public', 'country', 'countryid'), ('public', 'region', 'regionid'),
    ('public', 'city', 'cityid'), ('public', 'streets', 'streetid'),
    ('public', 'clients', 'clientid'), ('public', 'contacts', 'contactid'), ('public', 'users', 'userid'),
    ('deleted', 'city', 'cityid'), ('deleted', 'clients', 'clientid'), ('deleted', 'contacts', 'contactid')
) fields(schema_name, table_name, key_name);

DO $$
DECLARE
    item record;
    relation regclass;
BEGIN
    FOR item IN SELECT schema_name, table_name, key_name FROM alb_directory_journal.capture_scope
    LOOP
        relation := format('%I.%I', item.schema_name, item.table_name)::regclass;
        IF NOT EXISTS (SELECT 1 FROM pg_trigger WHERE tgrelid = relation AND tgname = 'alb_directory_row') THEN
            EXECUTE format(
                'CREATE TRIGGER alb_directory_row AFTER INSERT OR UPDATE OR DELETE ON %s
                 FOR EACH ROW EXECUTE PROCEDURE alb_directory_journal.capture_row(%L)', relation, item.key_name);
        END IF;
        IF NOT EXISTS (SELECT 1 FROM pg_trigger WHERE tgrelid = relation AND tgname = 'alb_directory_truncate') THEN
            EXECUTE format(
                'CREATE TRIGGER alb_directory_truncate BEFORE TRUNCATE ON %s
                 FOR EACH STATEMENT EXECUTE PROCEDURE alb_directory_journal.capture_truncate(%L)', relation, item.key_name);
        END IF;
        -- Импорт в режиме replica также меняет исходные данные. Отключённый вручную захват требует сверки истории.
        IF EXISTS (SELECT 1 FROM pg_trigger WHERE tgrelid = relation AND tgname = 'alb_directory_row' AND tgenabled = 'O') THEN
            EXECUTE format('ALTER TABLE %s ENABLE ALWAYS TRIGGER alb_directory_row', relation);
        END IF;
        IF EXISTS (SELECT 1 FROM pg_trigger WHERE tgrelid = relation AND tgname = 'alb_directory_truncate' AND tgenabled = 'O') THEN
            EXECUTE format('ALTER TABLE %s ENABLE ALWAYS TRIGGER alb_directory_truncate', relation);
        END IF;
    END LOOP;
    -- Проверка этого же списка перед загрузкой позволяет обнаружить отключённый захват.
    IF EXISTS (SELECT 1 FROM alb_directory_journal.capture_scope WHERE NOT enabled) THEN
        RAISE EXCEPTION 'Directory capture is disabled or changed for one or more relations.';
    END IF;
END $$;
COMMIT;
