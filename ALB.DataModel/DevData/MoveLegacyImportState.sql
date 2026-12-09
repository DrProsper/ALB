-- Перемещает существующее состояние переноса в служебную схему той же базы.
\set ON_ERROR_STOP on
SELECT current_database() = :'target_db' AND to_regclass('public."Projects"') IS NOT NULL AS correct_target \gset
\if :correct_target
\else
DO $$ BEGIN RAISE EXCEPTION 'Connect to the intended Alb database with the native Projects table'; END $$;
\endif

BEGIN;
SET LOCAL search_path TO pg_catalog, public;
SET LOCAL lock_timeout = '15s';
SELECT pg_advisory_xact_lock(hashtext('alb_directory_sync'), hashtext(current_database()));
SELECT pg_advisory_xact_lock(hashtext('ClientDirectoryService'));
CREATE SCHEMA IF NOT EXISTS temp;

DO $$
DECLARE
    table_name text;
BEGIN
    FOREACH table_name IN ARRAY ARRAY[
        'LegacyDirectoryLoad', 'LegacyWorkspaceState', 'LegacyEventMembers',
        'LegacyClientAlarms', 'LegacyImportedAlarmTargets', 'LegacyDirectoryConsumer',
        'LegacyDirectoryRows', 'LegacyDirectoryBatches', 'LegacyDirectoryRowChanges', 'LegacyDirectoryAppliedEvents'
    ] LOOP
        IF to_regclass(format('public.%I', table_name)) IS NOT NULL THEN
            -- SET SCHEMA сохраняет строки, ограничения и идентификатор таблицы.
            EXECUTE format('ALTER TABLE public.%I SET SCHEMA temp', table_name);
        END IF;
    END LOOP;
END $$;
COMMIT;
