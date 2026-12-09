-- Run after the core directory sync, before switching ownership to ALB.
\set ON_ERROR_STOP on
SELECT current_database() = :'target_db' AND :'source_db' <> current_database()
  AND EXISTS (SELECT FROM albase_directory_t0.load_info WHERE source_db = :'source_db') AS correct_target \gset
\if :correct_target
\else
DO $$ BEGIN RAISE EXCEPTION 'Connect to the intended Alb database with a matching directory baseline'; END $$;
\endif
BEGIN;
SET LOCAL search_path TO pg_catalog, public;
SET LOCAL lock_timeout = '15s';
SET LOCAL TIME ZONE 'UTC';
SELECT pg_advisory_xact_lock(hashtext('alb_directory_sync'), hashtext(current_database()));
SELECT pg_advisory_xact_lock(hashtext('ClientDirectoryService'));
SELECT import_author_id AS import_actor, import_time AS baseline_time FROM albase_directory_t0.load_info \gset
SELECT NOT EXISTS (SELECT FROM pg_extension WHERE extname='postgres_fdw') AS created_fdw \gset
CREATE EXTENSION IF NOT EXISTS postgres_fdw WITH SCHEMA public;
CREATE SERVER alb_workspace_source FOREIGN DATA WRAPPER postgres_fdw
  OPTIONS (dbname :'source_db', options '-c default_transaction_read_only=on', fetch_size '64');
CREATE USER MAPPING FOR CURRENT_USER SERVER alb_workspace_source OPTIONS (user 'postgres');
CREATE SCHEMA alb_workspace_fdw;
IMPORT FOREIGN SCHEMA public LIMIT TO (client_occupation,client_ministry,client_atgroup,eq_list,clients,contacts,client_docs,
 facts,contacts_facts,contacts_eq,client_compeq,subscriptions,projects,dogovor,serv,serv_hist,contacts_installed,operation_log,offer2,alarms,albase_params)
 FROM SERVER alb_workspace_source INTO alb_workspace_fdw;
CREATE SCHEMA IF NOT EXISTS albase_workspace;
REVOKE ALL ON SCHEMA albase_workspace FROM PUBLIC;
CREATE TABLE IF NOT EXISTS albase_workspace.source_state (
  target_table name NOT NULL, row_key jsonb NOT NULL, fingerprint bytea NOT NULL, PRIMARY KEY(target_table,row_key));
-- У повторявшихся пар участников могут отличаться признаки печати. Сохраняем каждую исходную строку.
CREATE TABLE IF NOT EXISTS albase_workspace.event_members (
  cont_factid integer PRIMARY KEY, contactid integer NOT NULL, factid integer NOT NULL, complete boolean, printed boolean);
CREATE TEMP TABLE src_members ON COMMIT DROP AS TABLE alb_workspace_fdw.contacts_facts;
INSERT INTO albase_workspace.event_members SELECT cont_factid,contactid,factid,complete,printed FROM src_members
 ON CONFLICT(cont_factid) DO UPDATE SET (contactid,factid,complete,printed) =
 (excluded.contactid,excluded.factid,excluded.complete,excluded.printed)
 WHERE (event_members.contactid,event_members.factid,event_members.complete,event_members.printed)
 IS DISTINCT FROM (excluded.contactid,excluded.factid,excluded.complete,excluded.printed);
DELETE FROM albase_workspace.event_members m WHERE NOT EXISTS (SELECT FROM src_members s WHERE s.cont_factid=m.cont_factid);

-- Один сеанс FDW видит согласованный снимок старой базы. На цели GUID стабильны для данного исходного ключа.
CREATE FUNCTION pg_temp.ws_id(kind text, i int) RETURNS uuid IMMUTABLE STRICT LANGUAGE sql AS
$$ SELECT md5('ALBASE/ClientWorkspace/' || kind || '/' || i)::uuid $$;

CREATE TEMP TABLE w_lookups ON COMMIT DROP AS
WITH raw(kind,i,code,n,en,uk,category,subcategory) AS (
  -- В Access профиль выбирается по group3. group1 и group2 — уровни классификации.
  SELECT 1,occupationid,NULL::text,coalesce(group3,''),NULL::text,NULL::text,group1,group2 FROM alb_workspace_fdw.client_occupation
  UNION ALL SELECT 2,ministryid,NULL,coalesce(nullif(ministry1,''),ministry3,ministry2,''),ministry2,ministry3,NULL,NULL FROM alb_workspace_fdw.client_ministry
  UNION ALL SELECT 3,at_groupid,trim(at_group),coalesce(at_gname,at_group,''),NULL,NULL,NULL,NULL FROM alb_workspace_fdw.client_atgroup
  UNION ALL SELECT 4,equipmentid,NULL,coalesce(group3,''),NULL,NULL,group1,group2 FROM alb_workspace_fdw.eq_list)
SELECT pg_temp.ws_id('lookup'||kind,i) AS "Id",kind AS "Kind",i AS "LegacyId",code AS "Code",n AS "Name",en AS "NameEnglish",
 uk AS "NameUkrainian",category AS "Category",subcategory AS "Subcategory",false AS "IsRetired" FROM raw;
-- В старой базе есть реальные строки оборудования без eqid. Отдельная архивная позиция
-- сохраняет их количество и признак конкурента и не предлагается для нового ввода.
INSERT INTO w_lookups
SELECT pg_temp.ws_id('equipment-unspecified',0),4,NULL,NULL,'Не указано','Unspecified','Не вказано',NULL,NULL,true
WHERE EXISTS (SELECT FROM alb_workspace_fdw.contacts_eq WHERE eqid IS NULL);
CREATE TEMP TABLE w_clients ON COMMIT DROP AS
SELECT c."Id", p."Id" AS "ProfileId",m."Id" AS "MinistryId",g."Id" AS "ApplicationGroupId",
 nullif(trim(s.at_group),'') AS "LegacyApplicationGroupCode",coalesce(s.flag_compet,false) AS "HasCompetitorEquipment"
FROM alb_workspace_fdw.clients s LEFT JOIN "Clients" c ON c."ClientIdOld"=s.clientid
LEFT JOIN w_lookups p ON p."Kind"=1 AND p."LegacyId"=s.occupationid
LEFT JOIN w_lookups m ON m."Kind"=2 AND m."LegacyId"=s.ministryid
-- Точки в at_group обозначают несколько разделителей. VBA хранит только код, а точный вариант восстановить нельзя.
LEFT JOIN (SELECT "Code",(array_agg("Id"))[1] AS "Id" FROM w_lookups WHERE "Kind"=3 GROUP BY "Code" HAVING count(*)=1) g ON g."Code"=nullif(trim(s.at_group),'');
CREATE TEMP TABLE w_contacts ON COMMIT DROP AS
SELECT c."Id",coalesce(s.exported,false) AS "IsExported",coalesce(s.flag_installed,false) AS "HasInstalledEquipment",
  s.skype AS "Skype",s.icq AS "Icq", log.added_at AT TIME ZONE 'UTC' AS "LegacyAddedAt"
FROM alb_workspace_fdw.contacts s LEFT JOIN "Contacts" c ON c."ContactIdOld"=s.contactid
LEFT JOIN (SELECT row_id,max(operation_date) added_at FROM alb_workspace_fdw.operation_log
           WHERE table_id=2 AND operation='Add' GROUP BY row_id) log ON log.row_id=s.contactid;

CREATE TEMP TABLE w_events ON COMMIT DROP AS
SELECT pg_temp.ws_id('event',s.factid) AS "Id",s.factid AS "LegacyId",coalesce(s.fact_name,'') AS "Name",coalesce(s.fact_group,'') AS "Group",
 u."UserId" AS "ResponsibleId",coalesce(s.fact_complete,false) AS "IsComplete",s.complete_date AS "CompletedOn",
 coalesce(u."UserId",:'import_actor'::uuid) AS "AuthorId",coalesce(u."UserId",:'import_actor'::uuid) AS "OwnerId",
 :'baseline_time'::timestamptz AS "CreateTime",:'baseline_time'::timestamptz AS "ModifyTime",false AS "IsDeleted"
 FROM alb_workspace_fdw.facts s LEFT JOIN "Users" u ON u."UserIdOld"=s.userid;
CREATE TEMP TABLE w_members ON COMMIT DROP AS
SELECT c."Id" AS "ContactId",e."Id" AS "EventId",bool_or(coalesce(s.complete,false)) AS "IsComplete",bool_or(coalesce(s.printed,false)) AS "IsPrinted"
FROM src_members s LEFT JOIN "Contacts" c ON c."ContactIdOld"=s.contactid LEFT JOIN w_events e ON e."LegacyId"=s.factid GROUP BY 1,2;
CREATE TEMP TABLE w_equipment ON COMMIT DROP AS
SELECT pg_temp.ws_id('equipment',s.contactseqid) AS "Id",s.contactseqid AS "LegacyId",c."Id" AS "ContactId",
 CASE WHEN s.eqid IS NULL THEN pg_temp.ws_id('equipment-unspecified',0) ELSE l."Id" END AS "EquipmentId",s.quantity AS "Quantity",coalesce(s.concurent,false) AS "IsCompetitor"
FROM alb_workspace_fdw.contacts_eq s LEFT JOIN "Contacts" c ON c."ContactIdOld"=s.contactid LEFT JOIN w_lookups l ON l."Kind"=4 AND l."LegacyId"=s.eqid;
CREATE TEMP TABLE w_matrix ON COMMIT DROP AS
SELECT pg_temp.ws_id('matrix',s.compeqid) AS "Id",s.compeqid AS "LegacyId",c."Id" AS "ClientId",s.tab AS "Tab",s.row AS "Row",
 s.col AS "Column",s.value AS "Quantity",s.str_value AS "Text" FROM alb_workspace_fdw.client_compeq s LEFT JOIN "Clients" c ON c."ClientIdOld"=s.clientid;
CREATE TEMP TABLE w_subs ON COMMIT DROP AS
SELECT pg_temp.ws_id('subscription',s.subscribeid) AS "Id",c."Id" AS "ClientId",u."UserId" AS "RecipientId",s.subscribe_type_id AS "Kind"
FROM alb_workspace_fdw.subscriptions s LEFT JOIN "Clients" c ON c."ClientIdOld"=s.clientid LEFT JOIN "Users" u ON u."UserIdOld"=s.userid;
CREATE TEMP TABLE w_docs ON COMMIT DROP AS
SELECT pg_temp.ws_id('doc',s.cldocid) AS "Id",s.cldocid AS "LegacyId",c."Id" AS "ClientId",s.doc_date AS "DocumentDate",
 'ALBASE-'||s.cldocid||'.ole' AS "FileName",NULL::text AS "ContentType",s.document AS "Content",s.notes AS "Notes",
 coalesce(u."UserId",:'import_actor'::uuid) AS "AuthorId",coalesce(u."UserId",:'import_actor'::uuid) AS "OwnerId",
 :'baseline_time'::timestamptz AS "CreateTime",:'baseline_time'::timestamptz AS "ModifyTime",false AS "IsDeleted"
FROM alb_workspace_fdw.client_docs s LEFT JOIN "Clients" c ON c."ClientIdOld"=s.clientid LEFT JOIN "Users" u ON u."UserIdOld"=s.authorid;
CREATE TEMP TABLE w_refs ON COMMIT DROP AS
WITH records(kind,id,clientid,contactid,ownerid,dt,num,description,warning) AS (
 SELECT 1,projectid,clientid,contactid,ownerid,project_date,concat(trim(prefix),project_no),instruments,false FROM alb_workspace_fdw.projects
 UNION ALL SELECT 2,dogovorid,customerid,NULL,ownerid,dogovor_date,dogovor_no::text,NULL,false FROM alb_workspace_fdw.dogovor
 UNION ALL SELECT 3,servid,clientid,contactid,modifyid,date_install,system_ser,system_model,false FROM alb_workspace_fdw.serv
 UNION ALL SELECT 4,serv_histid,clientid,contactid,engineerid,hist_date,concat(servid,'/',string_no),coalesce(nullif(warning_notes,''),notes),coalesce(is_warning,false) FROM alb_workspace_fdw.serv_hist
 UNION ALL SELECT 5,cont_installid,clientid,contactid,modifyid,date_install,system_ser,system_model,false FROM alb_workspace_fdw.contacts_installed
 UNION ALL SELECT 6,customerid,customerid,NULL,NULL,max(modify_date)::date,NULL,NULL,false FROM alb_workspace_fdw.offer2
 WHERE customerid IS NOT NULL GROUP BY customerid)
SELECT kind AS "Kind",id AS "LegacyId",coalesce(c."Id",person."ClientId") AS "ClientId",person."Id" AS "ContactId",
 CASE WHEN kind=6 THEN :'import_actor'::uuid ELSE u."UserId" END AS "OwnerId",
 dt AS "Date",coalesce(num,'') AS "Number",description AS "Description",warning AS "IsWarning"
FROM records s LEFT JOIN "Clients" c ON c."ClientIdOld"=s.clientid LEFT JOIN "Contacts" person ON person."ContactIdOld"=s.contactid
 LEFT JOIN "Users" u ON u."UserIdOld"=s.ownerid WHERE c."Id" IS NOT NULL OR person."Id" IS NOT NULL OR kind=2 AND id=1;

-- Реестр исходных контрольных сумм отделяет новую правку ALBASE от повторной доставки.
-- При неизменившемся источнике запуск не перезаписывает правки ALB. Удаление распространяется только на ранее полученные ключи.
CREATE TEMP TABLE w_signatures (row_key jsonb PRIMARY KEY,fingerprint bytea NOT NULL) ON COMMIT DROP;
CREATE TEMP TABLE w_counts(target_table name,changed bigint,removed bigint) ON COMMIT DROP;
CREATE FUNCTION pg_temp.apply_workspace(target name, source_table regclass, keys text[], missing text DEFAULT 'delete', partial_update boolean DEFAULT false) RETURNS void LANGUAGE plpgsql AS $$
DECLARE cols text; nonkeys text; incoming text; eq text; keyexpr text; hashcols text; changed bigint; removed bigint;
BEGIN
 SELECT string_agg(format('%I',attname),', ' ORDER BY attnum),
    string_agg(format('%1$I=excluded.%1$I',attname),', ' ORDER BY attnum) FILTER(WHERE attname<>ALL(keys) AND attname<>'Id'),
    string_agg(format('%1$I=s.%1$I',attname),', ' ORDER BY attnum) FILTER(WHERE attname<>ALL(keys)),
    string_agg(CASE WHEN attname='Content' THEN 'encode(sha256(s."Content"),''hex'')' ELSE format('s.%I',attname) END,', ' ORDER BY attnum)
 INTO cols,nonkeys,incoming,hashcols FROM pg_attribute WHERE attrelid=source_table AND attnum>0 AND NOT attisdropped;
 SELECT string_agg(format('%L,s.%I',k,k),', '),string_agg(format('t.%1$I=k.%1$I',k),' AND ') INTO keyexpr,eq FROM unnest(keys) k;
 TRUNCATE w_signatures;
 EXECUTE format('INSERT INTO w_signatures SELECT jsonb_build_object(%s), sha256(convert_to(jsonb_build_array(%s)::text,''UTF8'')) FROM %s s',keyexpr,hashcols,source_table);
 IF partial_update THEN
    EXECUTE format('UPDATE public.%I t SET %s FROM %s s JOIN w_signatures h ON h.row_key=jsonb_build_object(%s)
      LEFT JOIN albase_workspace.source_state old ON old.target_table=$1 AND old.row_key=h.row_key
      WHERE t."Id"=s."Id" AND old.fingerprint IS DISTINCT FROM h.fingerprint',target,incoming,source_table,keyexpr) USING target;
 ELSE
    EXECUTE format('INSERT INTO public.%I (%s) SELECT %s FROM %s s JOIN w_signatures h ON h.row_key=jsonb_build_object(%s)
      LEFT JOIN albase_workspace.source_state old ON old.target_table=$1 AND old.row_key=h.row_key WHERE old.fingerprint IS DISTINCT FROM h.fingerprint
      ON CONFLICT (%s) %s',target,cols,cols,source_table,keyexpr,
      (SELECT string_agg(format('%I',k),', ') FROM unnest(keys) k),
      coalesce('DO UPDATE SET '||nonkeys,'DO NOTHING')) USING target;
 END IF;
 GET DIAGNOSTICS changed=ROW_COUNT;
 removed:=0;
 IF missing<>'keep' THEN
   EXECUTE format('%s albase_workspace.source_state old CROSS JOIN LATERAL jsonb_populate_record(NULL::public.%I,old.row_key) k
     WHERE old.target_table=$1 AND NOT EXISTS(SELECT FROM w_signatures h WHERE h.row_key=old.row_key) AND %s',
     CASE missing WHEN 'archive' THEN format('UPDATE public.%I t SET "IsDeleted"=true FROM',target)
     WHEN 'retire' THEN format('UPDATE public.%I t SET "IsRetired"=true FROM',target)
     ELSE format('DELETE FROM public.%I t USING',target) END,target,eq)
     USING target;
   GET DIAGNOSTICS removed=ROW_COUNT;
 END IF;
 DELETE FROM albase_workspace.source_state old WHERE old.target_table=target AND NOT EXISTS(SELECT FROM w_signatures h WHERE h.row_key=old.row_key);
 INSERT INTO albase_workspace.source_state SELECT target,row_key,fingerprint FROM w_signatures
 ON CONFLICT(target_table,row_key) DO UPDATE SET fingerprint=excluded.fingerprint WHERE source_state.fingerprint<>excluded.fingerprint;
 INSERT INTO w_counts VALUES(target,changed,removed);
END $$;

DO $$ BEGIN
 IF EXISTS(SELECT FROM w_clients WHERE "Id" IS NULL) OR EXISTS(SELECT FROM w_contacts WHERE "Id" IS NULL) THEN
   RAISE EXCEPTION 'Synchronize core client and contact GUIDs before applying the workspace';
 END IF;
END $$;
SELECT pg_temp.apply_workspace('DirectoryLookups','w_lookups',ARRAY['Id'],'retire');
SELECT pg_temp.apply_workspace('Clients','w_clients',ARRAY['Id'],'keep',true);
SELECT pg_temp.apply_workspace('Contacts','w_contacts',ARRAY['Id'],'keep',true);
SELECT pg_temp.apply_workspace('DirectoryEvents','w_events',ARRAY['Id'],'archive');
SELECT pg_temp.apply_workspace('ContactEvents','w_members',ARRAY['ContactId','EventId']);
SELECT pg_temp.apply_workspace('ContactEquipment','w_equipment',ARRAY['Id']);
SELECT pg_temp.apply_workspace('ClientCompetitorCells','w_matrix',ARRAY['ClientId','Tab','Row','Column']);
SELECT pg_temp.apply_workspace('ClientSubscriptions','w_subs',ARRAY['ClientId','RecipientId','Kind']);
SELECT pg_temp.apply_workspace('ClientDocuments','w_docs',ARRAY['Id'],'archive');
SELECT pg_temp.apply_workspace('DirectoryBusinessReferences','w_refs',ARRAY['Kind','LegacyId']);

-- В старой очереди повторные события — отдельные строки. Храним каждое исходное сообщение,
-- но выдаём одно открытое уведомление получателю по конкретному контакту или организации.
CREATE TABLE IF NOT EXISTS albase_workspace.client_alarms (
  alarm_id integer PRIMARY KEY, payload jsonb NOT NULL, kind integer, present boolean NOT NULL, target_id uuid);
CREATE TABLE IF NOT EXISTS albase_workspace.imported_alarm_targets (id uuid PRIMARY KEY, is_review boolean NOT NULL);
CREATE TEMP TABLE w_alarms ON COMMIT DROP AS
SELECT a.alarmid AS alarm_id,to_jsonb(a) AS payload,a.complete,a.alarm_date AT TIME ZONE 'UTC' AS raised_at,
  CASE WHEN a.tableid=2 AND a.description LIKE 'Подписка: Изменение контакта.%' THEN 8
       WHEN a.tableid=1 AND a.description LIKE 'Подписка: Названия организации.%' THEN 7
       WHEN a.tableid=1 AND a.description LIKE 'Подписка: Установленное оборуд.%' THEN 6
       WHEN a.tableid=1 AND EXISTS (SELECT FROM alb_workspace_fdw.albase_params p WHERE p.companyid=0
         AND p.param_group='Customers' AND p.param_name='AlarmToControl' AND trim(p.param_value)=a.userid::text) THEN 0
  END AS kind, u."UserId" AS recipient, coalesce(c."Id", person."ClientId") AS client,
  coalesce(person."Id", c."Id") AS subject, :'import_actor'::uuid AS import_actor
FROM alb_workspace_fdw.alarms a LEFT JOIN "Users" u ON u."UserIdOld"=a.userid
LEFT JOIN "Clients" c ON a.tableid=1 AND c."ClientIdOld"=a.rowid
LEFT JOIN "Contacts" person ON a.tableid=2 AND person."ContactIdOld"=a.rowid
WHERE a.tableid IN (1,2);
CREATE TEMP TABLE changed_alarms ON COMMIT DROP AS
SELECT a.* FROM w_alarms a LEFT JOIN albase_workspace.client_alarms old USING(alarm_id)
WHERE old.present IS DISTINCT FROM true OR old.payload IS DISTINCT FROM a.payload OR old.kind IS DISTINCT FROM a.kind;
CREATE TEMP TABLE previous_alarm_targets ON COMMIT DROP AS
SELECT DISTINCT old.target_id FROM albase_workspace.client_alarms old WHERE old.present AND old.target_id IS NOT NULL AND
 (EXISTS (SELECT FROM changed_alarms a WHERE a.alarm_id=old.alarm_id) OR NOT EXISTS (SELECT FROM w_alarms a WHERE a.alarm_id=old.alarm_id));
DO $$
DECLARE a record; target uuid; removed bigint;
BEGIN
  FOR a IN SELECT * FROM changed_alarms ORDER BY raised_at,alarm_id LOOP
    target:=NULL;
    IF a.kind IS NOT NULL AND NOT coalesce(a.complete,false) THEN
      IF a.client IS NULL OR (a.kind<>0 AND a.recipient IS NULL) THEN
        RAISE EXCEPTION 'Missing directory key for source alarm %',a.alarm_id;
      END IF;
      IF a.kind=0 THEN
        SELECT "Id" INTO target FROM "ClientReviews" WHERE "ClientId"=a.client AND "CompletedAt" IS NULL FOR UPDATE;
        IF target IS NULL THEN
          INSERT INTO "ClientReviews" ("Id","ClientId","RequestedById","RequestedAt") VALUES
            (gen_random_uuid(),a.client,a.import_actor,coalesce(a.raised_at,transaction_timestamp())) RETURNING "Id" INTO target;
          INSERT INTO albase_workspace.imported_alarm_targets VALUES (target,true);
        END IF;
      ELSE
        SELECT "Id" INTO target FROM "DirectoryNotifications" WHERE "SubjectId"=a.subject AND "Kind"=a.kind
          AND "ClientId"=a.client AND "RecipientId"=a.recipient AND "ClosedAt" IS NULL FOR UPDATE;
        IF target IS NULL THEN
          INSERT INTO "DirectoryNotifications" ("Id","ClientId","SubjectId","RecipientId","Kind","RaisedAt") VALUES
            (gen_random_uuid(),a.client,a.subject,a.recipient,a.kind,coalesce(a.raised_at,transaction_timestamp())) RETURNING "Id" INTO target;
          INSERT INTO albase_workspace.imported_alarm_targets VALUES (target,false);
        ELSE
          UPDATE "DirectoryNotifications" SET "RaisedAt"=a.raised_at WHERE "Id"=target AND "RaisedAt"<a.raised_at;
        END IF;
      END IF;
    END IF;
    INSERT INTO albase_workspace.client_alarms VALUES (a.alarm_id,a.payload,a.kind,true,target)
      ON CONFLICT(alarm_id) DO UPDATE SET payload=excluded.payload,kind=excluded.kind,present=true,target_id=excluded.target_id;
  END LOOP;
  UPDATE albase_workspace.client_alarms old SET present=false WHERE present AND NOT EXISTS
    (SELECT FROM w_alarms current_row WHERE current_row.alarm_id=old.alarm_id);
  GET DIAGNOSTICS removed=ROW_COUNT;
  INSERT INTO w_counts VALUES ('client_alarms',(SELECT count(*) FROM changed_alarms),removed);
END $$;
-- Закрываем созданную импортом задачу лишь после исчезновения последнего исходного повтора.
-- Общая задача, созданная пользователем ALB, сохраняет собственный жизненный цикл.
CREATE TEMP TABLE finished_alarms ON COMMIT DROP AS
SELECT t.* FROM albase_workspace.imported_alarm_targets t JOIN previous_alarm_targets p ON p.target_id=t.id
WHERE NOT EXISTS (SELECT FROM albase_workspace.client_alarms a WHERE a.present AND a.target_id=t.id);
UPDATE "DirectoryNotifications" n SET "ClosedAt"=transaction_timestamp() FROM finished_alarms f
WHERE NOT f.is_review AND n."Id"=f.id AND n."ClosedAt" IS NULL;
UPDATE "ClientReviews" r SET "CompletedAt"=transaction_timestamp() FROM finished_alarms f
WHERE f.is_review AND r."Id"=f.id AND r."CompletedAt" IS NULL;
UPDATE "ClientReviewAssignments" a SET "ClosedAt"=transaction_timestamp() FROM finished_alarms f
WHERE f.is_review AND a."ReviewId"=f.id AND a."ClosedAt" IS NULL;
TABLE w_counts;
DROP SCHEMA alb_workspace_fdw CASCADE;
DROP USER MAPPING FOR CURRENT_USER SERVER alb_workspace_source;
DROP SERVER alb_workspace_source;
\if :created_fdw
DROP EXTENSION postgres_fdw;
\endif
COMMIT;
