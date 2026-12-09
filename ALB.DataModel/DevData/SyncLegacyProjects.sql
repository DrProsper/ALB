-- Загружает все исходные поля ALBASE прямо в единую таблицу проектов.
\set ON_ERROR_STOP on
BEGIN;
SET LOCAL search_path TO pg_catalog, public;
SET LOCAL lock_timeout = '15s';
SET LOCAL TIME ZONE 'UTC';
SELECT current_database() = :'target_db' AND current_database() <> :'source_db'
  AND EXISTS (SELECT FROM pg_attribute WHERE attrelid = to_regclass('public."Projects"')
      AND attname = 'EquipmentConfigurations' AND NOT attisdropped) AS correct_target \gset
\if :correct_target
\else
DO $$ BEGIN RAISE EXCEPTION 'Connect to the intended Alb database and apply the Projects migrations'; END $$;
\endif

SELECT pg_advisory_xact_lock(hashtext('alb_directory_sync'), hashtext(current_database()));
SELECT pg_advisory_xact_lock(hashtext('ClientDirectoryService'));
SELECT NOT EXISTS (SELECT FROM pg_extension WHERE extname='postgres_fdw') AS created_fdw \gset
CREATE EXTENSION IF NOT EXISTS postgres_fdw WITH SCHEMA public;
CREATE SERVER alb_projects_source FOREIGN DATA WRAPPER postgres_fdw
  OPTIONS (dbname :'source_db', options '-c default_transaction_read_only=on');
CREATE USER MAPPING FOR CURRENT_USER SERVER alb_projects_source OPTIONS (user 'postgres');
CREATE TEMP TABLE project_import_result (written bigint NOT NULL) ON COMMIT DROP;
IMPORT FOREIGN SCHEMA public LIMIT TO (projects, v_offers_eq_types_by_projectid, insteq_types)
    FROM SERVER alb_projects_source INTO pg_temp;
CREATE TEMP TABLE project_source ON COMMIT DROP AS TABLE pg_temp.projects;
ALTER TABLE project_source ADD PRIMARY KEY (projectid);

DO $$
DECLARE
    max_legacy_id CONSTANT bigint := 2147483647;
BEGIN
    IF EXISTS (SELECT FROM project_source WHERE projectid::bigint NOT BETWEEN 1 AND max_legacy_id) THEN
        RAISE EXCEPTION 'A source project ID is outside the positive int32 range of the ALB routes';
    END IF;
END $$;

-- При повторной загрузке исходный ключ сохраняет GUID проекта и ссылки на родителя.
CREATE TEMP TABLE project_keys ON COMMIT DROP AS
SELECT s.projectid::integer AS "LegacyId",
       coalesce(p."Id", md5('ALBASE/Project/' || s.projectid::text)::uuid) AS "Id"
FROM project_source s
LEFT JOIN public."Projects" p ON p."LegacyId" = s.projectid::integer;
ALTER TABLE project_keys ADD PRIMARY KEY ("LegacyId");

-- Представление объединяет все версии из offer и offer2. Убираем лишь совпадающие поисковые конфигурации.
CREATE TEMP TABLE project_equipment ON COMMIT DROP AS
WITH configurations AS (
    SELECT p.projectid, jsonb_build_object(
        'Description', o.eq_type_string,
        'Level1Id', nullif(o.eq_typeid1, 0), 'Level1Name', l1.eq_description,
        'Level2Id', nullif(o.eq_typeid2, 0), 'Level2Name', l2.eq_description,
        'Level3Id', nullif(o.eq_typeid3, 0), 'Level3Name', l3.eq_description,
        'Level4Id', nullif(o.eq_typeid4, 0), 'Level4Name', l4.eq_description) AS configuration
    FROM pg_temp.v_offers_eq_types_by_projectid o
    JOIN project_source p ON p.projectid::bigint = o.projectid::bigint
    LEFT JOIN pg_temp.insteq_types l1 ON l1.insteq_typeid = nullif(o.eq_typeid1, 0)
    LEFT JOIN pg_temp.insteq_types l2 ON l2.insteq_typeid = nullif(o.eq_typeid2, 0)
    LEFT JOIN pg_temp.insteq_types l3 ON l3.insteq_typeid = nullif(o.eq_typeid3, 0)
    LEFT JOIN pg_temp.insteq_types l4 ON l4.insteq_typeid = nullif(o.eq_typeid4, 0)
)
SELECT projectid, jsonb_agg(DISTINCT configuration ORDER BY configuration) AS configurations
FROM configurations GROUP BY projectid;
ALTER TABLE project_equipment ADD PRIMARY KEY (projectid);

CREATE TEMP TABLE project_import ON COMMIT DROP AS
SELECT keys."Id", keys."LegacyId",
       c."Id" AS "ClientId", k."Id" AS "ContactId", parent."Id" AS "ParentId",
       a."UserId" AS "AuthorId", u."UserId" AS "OwnerId",
       s.project_date::timestamp AT TIME ZONE 'UTC' AS "CreateTime",
       coalesce(s.modify_date, s.project_date)::timestamp AT TIME ZONE 'UTC' AS "ModifyTime",
       false AS "IsDeleted",
       s.nik_name AS "Title", s.notes AS "Notes", s.prefix AS "Prefix",
       s.project_no AS "ProjectNumber", s.project_date AS "ProjectDate", s.probable_date AS "ProbableDate",
       s.modify_date AS "LegacyModifyDate", s.prj_statusid AS "Status", s.instruments AS "Instruments",
       s.clientid AS "LegacyClientId", s.contactid AS "LegacyContactId",
       s.authorid::bigint AS "LegacyAuthorId", s.ownerid::bigint AS "LegacyOwnerId",
       s.parentid::bigint AS "LegacyParentId", s.parent_projectid AS "LegacyParentProjectId",
       s.currencyid AS "LegacyCurrencyId", s.factid AS "LegacyFactId",
       s.total_ddp AS "TotalDdp", s.total_cip AS "TotalCip", s.total_net AS "TotalNet",
       s.contract_sum AS "ContractSum", s.rate AS "Rate", s.unite AS "Unite",
       s.ddp_cip AS "DdpCip", s.tender AS "Tender", s.probability AS "Probability",
       s.at_group AS "AtGroup", s.money_source AS "MoneySource", s.segment AS "Segment",
       s.contact_status AS "ContactStatus", s.exported_shark AS "ExportedShark",
       s.notes1 AS "Notes1", s.notes2 AS "Notes2", s.solution_level AS "SolutionLevel",
       s.budget AS "Budget", s.market_code AS "MarketCode", s.customer_type AS "CustomerType",
       s.in_shark AS "InShark", s.sharkid AS "SharkId",
       s.project_initiator AS "ProjectInitiator", s.project_source AS "ProjectSource", s.app_code AS "AppCode",
       coalesce(eq.configurations, '[]'::jsonb) AS "EquipmentConfigurations"
FROM project_source s
JOIN project_keys keys ON keys."LegacyId" = s.projectid::integer
LEFT JOIN project_equipment eq ON eq.projectid = s.projectid
LEFT JOIN project_keys parent ON parent."LegacyId" = s.parent_projectid
LEFT JOIN public."Clients" c ON c."ClientIdOld" = s.clientid
LEFT JOIN public."Contacts" k ON k."ContactIdOld" = s.contactid
LEFT JOIN public."Users" a ON a."UserIdOld" = s.authorid
LEFT JOIN public."Users" u ON u."UserIdOld" = s.ownerid;
ALTER TABLE project_import ADD PRIMARY KEY ("LegacyId");

DO $$
DECLARE
    columns text;
    assignments text;
    expected_columns text;
    actual_columns text;
    rows_written bigint;
    mismatches bigint;
BEGIN
    IF EXISTS (SELECT FROM project_import WHERE "AuthorId" IS NULL OR "OwnerId" IS NULL) THEN
        RAISE EXCEPTION 'Synchronize the user profiles before loading the projects';
    END IF;

    SELECT string_agg(format('%I', attname), ', ' ORDER BY attnum),
           string_agg(format('%1$I = excluded.%1$I', attname), ', ' ORDER BY attnum)
               FILTER (WHERE attname NOT IN ('Id','LegacyId')),
           string_agg(format('s.%I', attname), ', ' ORDER BY attnum),
           string_agg(format('t.%I', attname), ', ' ORDER BY attnum)
      INTO columns, assignments, expected_columns, actual_columns
    FROM pg_attribute
    WHERE attrelid = 'pg_temp.project_import'::regclass AND attnum > 0 AND NOT attisdropped;

    EXECUTE format('INSERT INTO public."Projects" AS target (%1$s)
        SELECT %1$s FROM project_import
        ON CONFLICT ("LegacyId") DO UPDATE SET %2$s
        WHERE ROW(target.*) IS DISTINCT FROM ROW(excluded.*)', columns, assignments);
    GET DIAGNOSTICS rows_written = ROW_COUNT;
    INSERT INTO project_import_result VALUES (rows_written);

    EXECUTE format('SELECT count(*) FROM project_import s
        LEFT JOIN public."Projects" t USING ("LegacyId")
        WHERE t."LegacyId" IS NULL OR ROW(%s) IS DISTINCT FROM ROW(%s)',
        expected_columns, actual_columns) INTO mismatches;
    IF mismatches <> 0 THEN
        RAISE EXCEPTION 'Projects differ from the source snapshot (% rows)', mismatches;
    END IF;
END $$;

SELECT count(*) AS source_projects, (SELECT written FROM project_import_result) AS rows_written,
       count(*) FILTER (WHERE "ParentId" IS NOT NULL) AS parent_links,
       count(*) FILTER (WHERE "ClientId" IS NULL) AS missing_organizations,
       count(*) FILTER (WHERE "LegacyContactId"<>0 AND "ContactId" IS NULL) AS missing_nonzero_contacts,
       count(*) FILTER (WHERE jsonb_array_length("EquipmentConfigurations") > 0) AS configured_projects,
       sum(jsonb_array_length("EquipmentConfigurations")) AS unique_project_configurations
FROM project_import;

DROP FOREIGN TABLE pg_temp.projects, pg_temp.v_offers_eq_types_by_projectid, pg_temp.insteq_types;
DROP USER MAPPING FOR CURRENT_USER SERVER alb_projects_source;
DROP SERVER alb_projects_source;
\if :created_fdw
DROP EXTENSION postgres_fdw;
\endif
COMMIT;
