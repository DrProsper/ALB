-- Убирает промежуточные схемы после загрузки Projects и восстановления albase.deleted.
\set ON_ERROR_STOP on
BEGIN;
SET LOCAL search_path TO pg_catalog, public;
SET LOCAL lock_timeout = '15s';
SET LOCAL TIME ZONE 'UTC';
SELECT current_database() = :'target_db' AND current_database() <> :'source_db'
  AND to_regclass('public."Projects"') IS NOT NULL AND to_regnamespace('deleted') IS NOT NULL AS correct_target \gset
\if :correct_target
\else
DO $$ BEGIN RAISE EXCEPTION 'Connect to the intended Alb database with Projects and the restored deleted schema'; END $$;
\endif

SELECT pg_advisory_xact_lock(hashtext('alb_directory_sync'), hashtext(current_database()));
SELECT pg_advisory_xact_lock(hashtext('ClientDirectoryService'));
SELECT NOT EXISTS (SELECT FROM pg_extension WHERE extname='postgres_fdw') AS created_fdw \gset
CREATE EXTENSION IF NOT EXISTS postgres_fdw WITH SCHEMA public;
CREATE SERVER alb_archive_check FOREIGN DATA WRAPPER postgres_fdw
    OPTIONS (dbname :'source_db', options '-c default_transaction_read_only=on');
CREATE USER MAPPING FOR CURRENT_USER SERVER alb_archive_check OPTIONS (user 'postgres');
CREATE TEMP TABLE legacy_archive_check (table_name name PRIMARY KEY, rows bigint NOT NULL) ON COMMIT DROP;
IMPORT FOREIGN SCHEMA deleted FROM SERVER alb_archive_check INTO pg_temp;
DO $$
DECLARE
    archived_table record;
    differs boolean;
    rows_count bigint;
BEGIN
    FOR archived_table IN
        SELECT relname FROM pg_class WHERE relnamespace=pg_my_temp_schema() AND relkind='f' ORDER BY relname
    LOOP
        EXECUTE format('SELECT EXISTS (
            (TABLE pg_temp.%1$I EXCEPT ALL TABLE deleted.%1$I)
            UNION ALL
            (TABLE deleted.%1$I EXCEPT ALL TABLE pg_temp.%1$I))', archived_table.relname) INTO differs;
        IF differs THEN RAISE EXCEPTION 'Archive rows differ in deleted.%', archived_table.relname; END IF;
        EXECUTE format('SELECT count(*) FROM deleted.%I', archived_table.relname) INTO rows_count;
        INSERT INTO legacy_archive_check VALUES (archived_table.relname, rows_count);
        EXECUTE format('DROP FOREIGN TABLE pg_temp.%I', archived_table.relname);
    END LOOP;
    IF NOT EXISTS (SELECT FROM legacy_archive_check) OR EXISTS (
        SELECT FROM pg_tables t WHERE t.schemaname='deleted'
          AND NOT EXISTS (SELECT FROM legacy_archive_check a WHERE a.table_name=t.tablename)
    ) THEN
        RAISE EXCEPTION 'The set of archive tables does not match the source';
    END IF;
END $$;
TABLE legacy_archive_check;
DROP USER MAPPING FOR CURRENT_USER SERVER alb_archive_check;
DROP SERVER alb_archive_check;
\if :created_fdw
DROP EXTENSION postgres_fdw;
\endif

CREATE SCHEMA IF NOT EXISTS temp;

DO $$
DECLARE
    item record;
    types jsonb;
    rows jsonb;
    baseline jsonb := '{}'::jsonb;
BEGIN
    IF to_regclass('albase_directory_t0.load_info') IS NOT NULL THEN
        IF (SELECT count(*) FROM albase_directory_t0.load_info) <> 1 THEN
            RAISE EXCEPTION 'Expected one directory baseline record';
        END IF;
        -- Вместо десяти копий таблиц сохраняем исходный снимок и типы колонок в записи о загрузке.
        ALTER TABLE albase_directory_t0.load_info ADD COLUMN snapshot jsonb;
        FOR item IN SELECT * FROM (VALUES
            ('country','countryid'), ('region','regionid'), ('city','cityid'), ('streets','streetid'),
            ('clients','clientid'), ('contacts','contactid'), ('users','userid'),
            ('deleted_city','cityid'), ('deleted_clients','clientid'), ('deleted_contacts','contactid')
        ) AS source(table_name, key_name)
        LOOP
            SELECT jsonb_object_agg(attname, format_type(atttypid, atttypmod)) INTO types
            FROM pg_attribute WHERE attrelid=format('albase_directory_t0.%I', item.table_name)::regclass
              AND attnum > 0 AND NOT attisdropped;
            EXECUTE format('SELECT coalesce(jsonb_agg(to_jsonb(t) ORDER BY %I), ''[]''::jsonb)
                FROM albase_directory_t0.%I t', item.key_name, item.table_name) INTO rows;
            baseline := baseline || jsonb_build_object(item.table_name, jsonb_build_object('types',types,'rows',rows));
        END LOOP;
        UPDATE albase_directory_t0.load_info SET snapshot=baseline;
        ALTER TABLE albase_directory_t0.load_info ALTER COLUMN snapshot SET NOT NULL;
        ALTER TABLE albase_directory_t0.load_info RENAME TO "LegacyDirectoryLoad";
        ALTER TABLE albase_directory_t0."LegacyDirectoryLoad" SET SCHEMA temp;

        DROP TABLE albase_directory_t0.country, albase_directory_t0.region, albase_directory_t0.city,
            albase_directory_t0.streets, albase_directory_t0.clients, albase_directory_t0.contacts,
            albase_directory_t0.users, albase_directory_t0.deleted_city, albase_directory_t0.deleted_clients,
            albase_directory_t0.deleted_contacts;
    END IF;

    -- Служебные записи синхронизации сохраняют ключи и прежние отметки обработки.
    FOR item IN SELECT * FROM (VALUES
        ('albase_workspace','source_state','LegacyWorkspaceState'),
        ('albase_workspace','event_members','LegacyEventMembers'),
        ('albase_workspace','client_alarms','LegacyClientAlarms'),
        ('albase_workspace','imported_alarm_targets','LegacyImportedAlarmTargets'),
        ('albase_directory_sync','consumer','LegacyDirectoryConsumer'),
        ('albase_directory_sync','current_rows','LegacyDirectoryRows'),
        ('albase_directory_sync','batches','LegacyDirectoryBatches'),
        ('albase_directory_sync','row_changes','LegacyDirectoryRowChanges'),
        ('albase_directory_sync','applied_events','LegacyDirectoryAppliedEvents')
    ) AS moved(old_schema, old_name, new_name)
    LOOP
        IF to_regclass(format('%I.%I',item.old_schema,item.old_name)) IS NOT NULL THEN
            EXECUTE format('ALTER TABLE %I.%I RENAME TO %I',item.old_schema,item.old_name,item.new_name);
            EXECUTE format('ALTER TABLE %I.%I SET SCHEMA temp',item.old_schema,item.new_name);
        END IF;
    END LOOP;

    IF EXISTS (
        SELECT FROM public."DirectoryBusinessReferences" r WHERE r."Kind"=1
          AND NOT EXISTS (SELECT FROM public."Projects" p WHERE p."LegacyId"=r."LegacyId")
    ) THEN
        RAISE EXCEPTION 'Projects are missing from the new table';
    END IF;
    IF to_regclass('albase_workspace.projects') IS NOT NULL THEN
        IF EXISTS (
            SELECT FROM albase_workspace.projects s WHERE
              NOT EXISTS (SELECT FROM public."Projects" p WHERE p."LegacyId"=s.projectid::integer)
        ) THEN
            RAISE EXCEPTION 'An archived project is missing from the new table';
        END IF;
        DROP TABLE albase_workspace.projects;
    END IF;
    IF to_regclass('temp."LegacyWorkspaceState"') IS NOT NULL THEN
        DELETE FROM temp."LegacyWorkspaceState"
        WHERE target_table='DirectoryBusinessReferences' AND row_key->>'Kind'='1';
    END IF;
    DELETE FROM public."DirectoryBusinessReferences" WHERE "Kind"=1;
END $$;

DROP SCHEMA IF EXISTS albase_directory_t0;
DROP SCHEMA IF EXISTS albase_workspace;
DROP SCHEMA IF EXISTS albase_directory_sync;
DO $$ BEGIN
    IF EXISTS (SELECT FROM pg_namespace WHERE nspname NOT IN ('public','deleted','temp','information_schema')
        AND nspname !~ '^pg_') THEN
        RAISE EXCEPTION 'Unexpected schema in Alb. Review its objects before removing it';
    END IF;
END $$;
COMMIT;
