-- Первичное заполнение пустых справочников из локальной albase.
-- По умолчанию цель — отдельный пилот. Для Alb явно передайте -v target_db=Alb.
-- Параметры dry_run=on отменяют загрузку после сверки, verify_only=on сверяют уже сохранённый T0.
\set ON_ERROR_STOP on
\set VERBOSITY terse

\if :{?target_db}
\else
\set target_db alb_datamodel_pilot
\endif
\if :{?dry_run}
\else
\set dry_run off
\endif
\if :{?verify_only}
\else
\set verify_only off
\endif

SELECT current_database() = :'target_db'
       AND current_database() IN ('Alb', 'alb_datamodel_pilot') AS expected_db \gset
\if :expected_db
\else
DO $$ BEGIN RAISE EXCEPTION 'Connect to the explicit ALB directory target.'; END $$;
\endif

\if :verify_only
BEGIN ISOLATION LEVEL REPEATABLE READ READ ONLY;
\else
BEGIN;
\endif
SET LOCAL search_path TO pg_catalog, public;
SET LOCAL TIME ZONE 'UTC';

\if :verify_only
-- Проверяем сохранённый снимок без соединения с источником.
\else
SET LOCAL lock_timeout = '10s';

-- Пока идёт первичная загрузка, читатели видят прежнее состояние, а запись в справочники ждёт фиксации.
LOCK TABLE "Users", "UserNames", "AddressObjects", "AddressObjectNames", "Countries", "Regions",
    "Cities", "Streets", "Addresses", "AddressTexts", "Clients", "ClientTranslations", "Contacts",
    "ContactTranslations" IN SHARE ROW EXCLUSIVE MODE;

DO $$
BEGIN
    IF to_regnamespace('albase_directory_t0') IS NOT NULL
        OR EXISTS (SELECT 1 FROM "AddressObjects") OR EXISTS (SELECT 1 FROM "Addresses")
        OR EXISTS (SELECT 1 FROM "Clients") OR EXISTS (SELECT 1 FROM "Contacts") THEN
        RAISE EXCEPTION 'The initial import requires empty directories and no saved T0. Verify the existing load instead.';
    END IF;
END $$;

SELECT clock_timestamp() AS capture_started_at,
       NOT EXISTS (SELECT 1 FROM pg_extension WHERE extname = 'postgres_fdw') AS created_fdw \gset

CREATE EXTENSION IF NOT EXISTS postgres_fdw WITH SCHEMA public;
CREATE SERVER alb_directory_source FOREIGN DATA WRAPPER postgres_fdw
    OPTIONS (dbname 'albase', options '-c default_transaction_read_only=on', fetch_size '1000');
CREATE USER MAPPING FOR CURRENT_USER SERVER alb_directory_source OPTIONS (user 'postgres');
CREATE SCHEMA alb_directory_live_fdw;
CREATE SCHEMA alb_directory_archive_fdw;

IMPORT FOREIGN SCHEMA public LIMIT TO (country, region, city, streets, clients, contacts, users)
    FROM SERVER alb_directory_source INTO alb_directory_live_fdw;
IMPORT FOREIGN SCHEMA deleted LIMIT TO (city, clients, contacts)
    FROM SERVER alb_directory_source INTO alb_directory_archive_fdw;

-- Одна сессия postgres_fdw читает все таблицы в одном снимке. Сохраняем исходные
-- колонки и архивы для сверки и будущего сравнения, включая regionid=0.
CREATE SCHEMA albase_directory_t0;
REVOKE ALL ON SCHEMA albase_directory_t0 FROM PUBLIC;
CREATE TABLE albase_directory_t0.country AS TABLE alb_directory_live_fdw.country;
CREATE TABLE albase_directory_t0.region AS TABLE alb_directory_live_fdw.region;
CREATE TABLE albase_directory_t0.city AS TABLE alb_directory_live_fdw.city;
CREATE TABLE albase_directory_t0.streets AS TABLE alb_directory_live_fdw.streets;
CREATE TABLE albase_directory_t0.clients AS TABLE alb_directory_live_fdw.clients;
CREATE TABLE albase_directory_t0.contacts AS TABLE alb_directory_live_fdw.contacts;
CREATE TABLE albase_directory_t0.deleted_city AS TABLE alb_directory_archive_fdw.city;
CREATE TABLE albase_directory_t0.deleted_clients AS TABLE alb_directory_archive_fdw.clients;
CREATE TABLE albase_directory_t0.deleted_contacts AS TABLE alb_directory_archive_fdw.contacts;
-- Для авторства нужны только поля прикладного профиля и ФИО сотрудника.
CREATE TABLE albase_directory_t0.users AS
SELECT userid, user_name, nick, male, e_mail, active, culture,
       first_name1, middle_name1, last_name1, first_name2, middle_name2, last_name2,
       first_name3, middle_name3, last_name3
FROM alb_directory_live_fdw.users;

SELECT clock_timestamp() AS capture_finished_at \gset

ALTER TABLE albase_directory_t0.country ADD PRIMARY KEY (countryid);
ALTER TABLE albase_directory_t0.region ADD PRIMARY KEY (regionid);
ALTER TABLE albase_directory_t0.city ADD PRIMARY KEY (cityid);
ALTER TABLE albase_directory_t0.streets ADD PRIMARY KEY (streetid);
ALTER TABLE albase_directory_t0.clients ADD PRIMARY KEY (clientid);
ALTER TABLE albase_directory_t0.contacts ADD PRIMARY KEY (contactid);
ALTER TABLE albase_directory_t0.users ADD PRIMARY KEY (userid);
ALTER TABLE albase_directory_t0.deleted_city ADD PRIMARY KEY (cityid);
ALTER TABLE albase_directory_t0.deleted_clients ADD PRIMARY KEY (clientid);
ALTER TABLE albase_directory_t0.deleted_contacts ADD PRIMARY KEY (contactid);

DROP FOREIGN TABLE
    alb_directory_live_fdw.country, alb_directory_live_fdw.region, alb_directory_live_fdw.city,
    alb_directory_live_fdw.streets, alb_directory_live_fdw.clients, alb_directory_live_fdw.contacts,
    alb_directory_live_fdw.users, alb_directory_archive_fdw.city, alb_directory_archive_fdw.clients,
    alb_directory_archive_fdw.contacts;
DROP SCHEMA alb_directory_live_fdw, alb_directory_archive_fdw;
DROP USER MAPPING FOR CURRENT_USER SERVER alb_directory_source;
DROP SERVER alb_directory_source;
\if :created_fdw
DROP EXTENSION postgres_fdw;
\endif

-- LanguageId 1 соответствует AppOptions.DefaultCulture в начальном справочнике языков.
SELECT "Culture" AS profile_culture
FROM "Languages" WHERE "LanguageId" = 1 \gset

-- Берём GUID из INSERT. У существующих сотрудников, например Guru, старый ключ тоже может быть пустым.
INSERT INTO "Users" ("UserName", "Nick", "EMail", "Active", "Culture")
VALUES ('albase-import', '', '', false, :'profile_culture')
RETURNING "UserId" AS import_author_id \gset

CREATE TABLE albase_directory_t0.load_info AS
SELECT 'albase'::text AS source_db, current_database() AS target_db,
       :'capture_started_at'::timestamptz AS capture_started_at,
       :'capture_finished_at'::timestamptz AS capture_finished_at,
       transaction_timestamp() AS import_time, :'import_author_id'::uuid AS import_author_id,
       (SELECT max("MigrationId") FROM "__EFMigrationsHistory") AS target_migration;

-- Сопоставление только по подтверждённому старому ключу сохраняет ранее выданные GUID и IdentityUserId.
INSERT INTO "Users" ("UserIdOld", "UserName", "Nick", "Male", "EMail", "Active", "Culture")
SELECT userid, user_name, nick, male, COALESCE(e_mail, ''), COALESCE(active, false),
       COALESCE(NULLIF(culture, ''), :'profile_culture')
FROM albase_directory_t0.users
ON CONFLICT ("UserIdOld") DO NOTHING;

INSERT INTO "UserNames" ("UserId", "LanguageId", "FirstName", "MiddleName", "LastName")
SELECT target."UserId", names.language_id, COALESCE(names.first_name, ''),
       COALESCE(names.middle_name, ''), COALESCE(names.last_name, '')
FROM albase_directory_t0.users legacy
JOIN "Users" target ON target."UserIdOld" = legacy.userid
CROSS JOIN LATERAL (VALUES
    (1, legacy.first_name1, legacy.middle_name1, legacy.last_name1),
    (2, legacy.first_name2, legacy.middle_name2, legacy.last_name2),
    (3, legacy.first_name3, legacy.middle_name3, legacy.last_name3)
) AS names(language_id, first_name, middle_name, last_name)
WHERE num_nonnulls(names.first_name, names.middle_name, names.last_name) <> 0
  AND NOT EXISTS (
      SELECT 1 FROM "UserNames" existing
      WHERE existing."UserId" = target."UserId" AND existing."LanguageId" = names.language_id
  );

-- ObjectType values follow AddressObjectType. Region 0 is the legacy "<нет>" entry.
CREATE TEMP TABLE legacy_place ON COMMIT DROP AS
SELECT gen_random_uuid() AS id, source.*
FROM (
    SELECT 1 AS kind, countryid AS legacy_id, country1 AS name_ru, country2 AS name_en, country3 AS name_uk
    FROM albase_directory_t0.country
    UNION ALL
    SELECT 2, regionid, region1, region2, region3 FROM albase_directory_t0.region WHERE regionid <> 0
    UNION ALL
    SELECT 3, cityid, city1, city2, city3 FROM albase_directory_t0.city
    UNION ALL
    SELECT 5, streetid, street1, street2, street3 FROM albase_directory_t0.streets
) source;

CREATE TEMP TABLE legacy_place_type ON COMMIT DROP AS
SELECT gen_random_uuid() AS id, source.*
FROM (
    SELECT DISTINCT 4 AS kind, prefix AS name_ru, prefix2 AS name_en, prefix3 AS name_uk
    FROM albase_directory_t0.city
    UNION ALL
    SELECT DISTINCT 6, prefix, prefix2, prefix3 FROM albase_directory_t0.streets
    WHERE btrim(prefix) <> '' OR btrim(prefix2) <> '' OR btrim(prefix3) <> ''
) source;

INSERT INTO "AddressObjects" ("Id", "ObjectType", "AuthorId", "OwnerId")
SELECT p.id, p.kind, actor.import_author_id, actor.import_author_id
FROM (
    SELECT id, kind FROM legacy_place
    UNION ALL
    SELECT id, kind FROM legacy_place_type
) AS p
CROSS JOIN albase_directory_t0.load_info actor;

INSERT INTO "AddressObjectNames" ("Id", "AddressObjectId", "LanguageId", "Name")
SELECT gen_random_uuid(), p.id, names.language_id, names.name
FROM (
    SELECT id, name_ru, name_en, name_uk FROM legacy_place
    UNION ALL
    SELECT id, name_ru, name_en, name_uk FROM legacy_place_type
) AS p
CROSS JOIN LATERAL (VALUES (1, p.name_ru), (2, p.name_en), (3, p.name_uk)) AS names(language_id, name);

INSERT INTO "Countries" ("Id", "CountryIdOld", "CountryShort", "PhoneCode")
SELECT p.id, source.countryid, source.country_short, source.phone_code
FROM albase_directory_t0.country source
JOIN legacy_place p ON p.kind = 1 AND p.legacy_id = source.countryid;

INSERT INTO "Regions" ("Id", "RegionIdOld", "CountryId")
SELECT p.id, source.regionid, country."Id"
FROM albase_directory_t0.region source
JOIN legacy_place p ON p.kind = 2 AND p.legacy_id = source.regionid
JOIN "Countries" country ON country."CountryIdOld" = source.countryid;

-- A city with no known region can inherit a country from its linked clients
-- when they point to exactly one valid country.
WITH city_country AS (
    SELECT client.cityid, min(client.countryid) AS countryid
    FROM albase_directory_t0.clients client
    JOIN "Countries" country ON country."CountryIdOld" = NULLIF(client.countryid, 0)
    GROUP BY client.cityid
    HAVING count(DISTINCT client.countryid) = 1
)
INSERT INTO "Cities" ("Id", "CityIdOld", "RegionId", "CountryId", "Zipcode", "PhoneCode", "CityTypeId")
SELECT p.id, source.cityid, region."Id", COALESCE(region."CountryId", country."Id"),
       source.zipcode, source.phone_code, place_type.id
FROM albase_directory_t0.city source
JOIN legacy_place p ON p.kind = 3 AND p.legacy_id = source.cityid
LEFT JOIN "Regions" region ON region."RegionIdOld" = NULLIF(source.regionid, 0)
LEFT JOIN city_country guessed ON guessed.cityid = source.cityid
LEFT JOIN "Countries" country ON country."CountryIdOld" = guessed.countryid
JOIN legacy_place_type place_type ON place_type.kind = 4 AND
    (place_type.name_ru, place_type.name_en, place_type.name_uk) = (source.prefix, source.prefix2, source.prefix3);

INSERT INTO "Streets" ("Id", "StreetIdOld", "CityId", "StreetTypeId")
SELECT p.id, source.streetid, city."Id", place_type.id
FROM albase_directory_t0.streets source
JOIN legacy_place p ON p.kind = 5 AND p.legacy_id = source.streetid
JOIN "Cities" city ON city."CityIdOld" = source.cityid
LEFT JOIN legacy_place_type place_type ON place_type.kind = 6 AND
    (place_type.name_ru, place_type.name_en, place_type.name_uk) = (source.prefix, source.prefix2, source.prefix3);

-- Производные ссылки следуют наиболее точной известной точке. Исходные тексты записываются ниже.
CREATE TEMP TABLE legacy_client_address ON COMMIT DROP AS
SELECT source.clientid, gen_random_uuid() AS id,
       CASE WHEN city."Id" IS NULL THEN COALESCE(region."CountryId", country."Id") ELSE city."CountryId" END AS country_id,
       CASE WHEN city."Id" IS NULL THEN region."Id" ELSE city."RegionId" END AS region_id,
       city."Id" AS city_id, street."Id" AS street_id
FROM albase_directory_t0.clients source
LEFT JOIN "Streets" street ON street."StreetIdOld" = NULLIF(source.streetid, 0)
LEFT JOIN "Cities" direct_city ON direct_city."CityIdOld" = NULLIF(source.cityid, 0)
LEFT JOIN "Cities" city ON city."Id" = COALESCE(street."CityId", direct_city."Id")
LEFT JOIN "Regions" region ON region."RegionIdOld" = NULLIF(source.regionid, 0)
LEFT JOIN "Countries" country ON country."CountryIdOld" = NULLIF(source.countryid, 0);

INSERT INTO "Addresses" ("Id", "CountryId", "RegionId", "CityId", "StreetId", "House", "ZipCode")
SELECT mapped.id, mapped.country_id, mapped.region_id, mapped.city_id, mapped.street_id,
       COALESCE(source.house, ''), COALESCE(source.zipcode, '')
FROM legacy_client_address mapped
JOIN albase_directory_t0.clients source USING (clientid);

INSERT INTO "AddressTexts" ("AddressId", "LanguageId", "Text")
SELECT mapped.id, names.language_id, names.address
FROM legacy_client_address mapped
JOIN albase_directory_t0.clients source USING (clientid)
CROSS JOIN LATERAL (VALUES (1, source.address1), (2, source.address2), (3, source.address3)) AS names(language_id, address)
WHERE names.address IS NOT NULL;

INSERT INTO "Clients" (
    "ClientIdOld", "AddressId", "UsePrimaryAddressAsLegal", "PreferredLanguageId",
    "Code", "RegistrationNumber", "VatNumber", "TaxNumber", "CountryPhoneCode", "AreaPhoneCode",
    "Phone", "AlternatePhone", "Fax", "AlternateFax", "Email", "Website", "Notes",
    "IsVip", "IsBlacklisted", "IsSupplier", "IsDealer", "IsCompetitor", "IsBlocked", "IsIso17025", "IsSanctionsChecked",
    "AuthorId", "OwnerId", "CreateTime", "ModifyTime", "IsDeleted"
)
SELECT source.clientid, mapped.id, NOT source.use_address_ur, source.langid,
       source.code, source.edrpou, source.vat_number, source.tax_number, source.country_phone, source.area_phone,
       source.phone, source.phone2, source.fax, source.fax2, source.e_mail, source.www, source.notes,
       source.flag_vip, source.flag_black, source.flag_supplier, source.flag_dealer,
       source.is_competitor, source.blocked, source.iso17025, source.not_sanctions,
       COALESCE(author."UserId", actor.import_author_id), COALESCE(owner."UserId", author."UserId", actor.import_author_id),
       COALESCE(source.create_date::timestamp AT TIME ZONE 'UTC', CURRENT_TIMESTAMP),
       COALESCE(COALESCE(source.modify_date, source.create_date)::timestamp AT TIME ZONE 'UTC', CURRENT_TIMESTAMP),
       false
FROM albase_directory_t0.clients source
JOIN legacy_client_address mapped USING (clientid)
CROSS JOIN albase_directory_t0.load_info actor
LEFT JOIN "Users" author ON author."UserIdOld" = source.authorid
LEFT JOIN "Users" owner ON owner."UserIdOld" = source.modifyed;

UPDATE "Clients" client
SET "ParentId" = parent."Id"
FROM albase_directory_t0.clients source
JOIN "Clients" parent ON parent."ClientIdOld" = NULLIF(source.parentid, 0)
WHERE client."ClientIdOld" = source.clientid;

INSERT INTO "ClientTranslations" ("ClientId", "LanguageId", "Name", "ExtendedName", "LegalAddress")
SELECT client."Id", names.language_id, names.name, names.extended_name, names.legal_address
FROM albase_directory_t0.clients source
JOIN "Clients" client ON client."ClientIdOld" = source.clientid
CROSS JOIN LATERAL (VALUES
    (1, source.client_name1, NULL::text, source.address_ur1),
    (2, source.client_name2, NULL::text, source.address_ur2),
    (3, source.client_name3, source.client_name3_lng, source.address_ur3)
) AS names(language_id, name, extended_name, legal_address)
WHERE num_nonnulls(names.name, names.extended_name, names.legal_address) <> 0;

INSERT INTO "Contacts" (
    "ContactIdOld", "ClientId", "PreferredLanguageId", "PrintLanguageId", "Department", "Email",
    "Phone", "AlternatePhone", "MobilePhone", "AlternateMobilePhone", "HomePhone", "Fax", "AlternateFax",
    "BirthDate", "Notes", "IsBlacklisted", "AuthorId", "OwnerId", "CreateTime", "ModifyTime", "IsDeleted"
)
SELECT source.contactid, client."Id", source.langid, NULLIF(source.print_langid, 0), source.department, source.e_mail,
       source.phone1, source.phone2, source.mobile_phone, source.mobile_phone2, source.home_phone, source.fax1, source.fax2,
       source.birsday, source.notes, source.black_list,
       COALESCE(author."UserId", actor.import_author_id), COALESCE(owner."UserId", author."UserId", actor.import_author_id),
       COALESCE(source.create_date::timestamp AT TIME ZONE 'UTC', CURRENT_TIMESTAMP),
       COALESCE(COALESCE(source.modify_date, source.create_date)::timestamp AT TIME ZONE 'UTC', CURRENT_TIMESTAMP),
       false
FROM albase_directory_t0.contacts source
JOIN "Clients" client ON client."ClientIdOld" = source.clientid
CROSS JOIN albase_directory_t0.load_info actor
LEFT JOIN "Users" author ON author."UserIdOld" = source.authorid
LEFT JOIN "Users" owner ON owner."UserIdOld" = source.modifyed;

INSERT INTO "ContactTranslations" ("ContactId", "LanguageId", "Salutation", "FirstName", "MiddleName", "LastName", "JobTitle")
SELECT contact."Id", names.language_id, names.salutation, names.first_name, names.middle_name, names.last_name, names.job_title
FROM albase_directory_t0.contacts source
JOIN "Contacts" contact ON contact."ContactIdOld" = source.contactid
CROSS JOIN LATERAL (VALUES
    (1, source.prefix, source.first_name, source.middle_name, source.last_name, source.person),
    (2, source.prefix_eng, source.first_name_eng, source.middle_name_eng, source.last_name_eng, source.person_eng),
    (3, source.prefix_ukr, source.first_name_ukr, source.middle_name_ukr, source.last_name_ukr, source.person_ukr)
) AS names(language_id, salutation, first_name, middle_name, last_name, job_title)
WHERE num_nonnulls(names.salutation, names.first_name, names.middle_name, names.last_name, names.job_title) <> 0;

\endif


-- Сначала сравниваем множества ключей, затем связи и значения, которые преобразует импорт.
WITH source_keys(kind, old_id) AS (
    SELECT 'country', countryid FROM albase_directory_t0.country
    UNION ALL SELECT 'region', regionid FROM albase_directory_t0.region WHERE regionid <> 0
    UNION ALL SELECT 'city', cityid FROM albase_directory_t0.city
    UNION ALL SELECT 'street', streetid FROM albase_directory_t0.streets
    UNION ALL SELECT 'client', clientid FROM albase_directory_t0.clients
    UNION ALL SELECT 'contact', contactid FROM albase_directory_t0.contacts
), alb_keys(kind, old_id) AS (
    SELECT 'country', "CountryIdOld" FROM "Countries"
    UNION ALL SELECT 'region', "RegionIdOld" FROM "Regions"
    UNION ALL SELECT 'city', "CityIdOld" FROM "Cities"
    UNION ALL SELECT 'street', "StreetIdOld" FROM "Streets"
    UNION ALL SELECT 'client', "ClientIdOld" FROM "Clients"
    UNION ALL SELECT 'contact', "ContactIdOld" FROM "Contacts"
), address_objects(kind, id, old_id, expected_type) AS (
    SELECT 'country', "Id", "CountryIdOld", 1 FROM "Countries"
    UNION ALL SELECT 'region', "Id", "RegionIdOld", 2 FROM "Regions"
    UNION ALL SELECT 'city', "Id", "CityIdOld", 3 FROM "Cities"
    UNION ALL SELECT 'street', "Id", "StreetIdOld", 5 FROM "Streets"
), source_places(kind, old_id, name_ru, name_en, name_uk) AS (
    SELECT 'country', countryid, country1, country2, country3 FROM albase_directory_t0.country
    UNION ALL SELECT 'region', regionid, region1, region2, region3 FROM albase_directory_t0.region WHERE regionid <> 0
    UNION ALL SELECT 'city', cityid, city1, city2, city3 FROM albase_directory_t0.city
    UNION ALL SELECT 'street', streetid, street1, street2, street3 FROM albase_directory_t0.streets
), expected_place_names AS (
    SELECT kind, old_id, names.language_id, names.name
    FROM source_places
    CROSS JOIN LATERAL (VALUES (1, name_ru), (2, name_en), (3, name_uk)) names(language_id, name)
), actual_place_names AS (
    SELECT place.kind, place.old_id, names."LanguageId", names."Name"
    FROM address_objects place
    JOIN "AddressObjectNames" names ON names."AddressObjectId" = place.id
), city_country AS (
    SELECT client.cityid, min(client.countryid) AS countryid
    FROM albase_directory_t0.clients client
    JOIN "Countries" country ON country."CountryIdOld" = NULLIF(client.countryid, 0)
    GROUP BY client.cityid HAVING count(DISTINCT client.countryid) = 1
), type_names AS (
    SELECT obj."Id", obj."ObjectType", ru."Name" AS name_ru, en."Name" AS name_en, uk."Name" AS name_uk
    FROM "AddressObjects" obj
    LEFT JOIN "AddressObjectNames" ru ON ru."AddressObjectId" = obj."Id" AND ru."LanguageId" = 1
    LEFT JOIN "AddressObjectNames" en ON en."AddressObjectId" = obj."Id" AND en."LanguageId" = 2
    LEFT JOIN "AddressObjectNames" uk ON uk."AddressObjectId" = obj."Id" AND uk."LanguageId" = 3
    WHERE obj."ObjectType" IN (4, 6)
), client_address AS (
    SELECT s.clientid, COALESCE(s.house, '') AS house, COALESCE(s.zipcode, '') AS zipcode,
           CASE WHEN city."Id" IS NULL THEN COALESCE(region."CountryId", country."Id") ELSE city."CountryId" END AS country_id,
           CASE WHEN city."Id" IS NULL THEN region."Id" ELSE city."RegionId" END AS region_id,
           city."Id" AS city_id, street."Id" AS street_id
    FROM albase_directory_t0.clients s
    LEFT JOIN "Streets" street ON street."StreetIdOld" = NULLIF(s.streetid, 0)
    LEFT JOIN "Cities" direct_city ON direct_city."CityIdOld" = NULLIF(s.cityid, 0)
    LEFT JOIN "Cities" city ON city."Id" = COALESCE(street."CityId", direct_city."Id")
    LEFT JOIN "Regions" region ON region."RegionIdOld" = NULLIF(s.regionid, 0)
    LEFT JOIN "Countries" country ON country."CountryIdOld" = NULLIF(s.countryid, 0)
), expected_address_texts AS (
    SELECT source.clientid, names.language_id, names.address
    FROM albase_directory_t0.clients source
    CROSS JOIN LATERAL (VALUES (1, source.address1), (2, source.address2), (3, source.address3)) names(language_id, address)
    WHERE names.address IS NOT NULL
), actual_address_texts AS (
    SELECT client."ClientIdOld", texts."LanguageId", texts."Text"
    FROM "Clients" client JOIN "AddressTexts" texts ON texts."AddressId" = client."AddressId"
), expected_client_names AS (
    SELECT s.clientid, names.*
    FROM albase_directory_t0.clients s
    CROSS JOIN LATERAL (VALUES
        (1, s.client_name1, NULL::text, s.address_ur1),
        (2, s.client_name2, NULL::text, s.address_ur2),
        (3, s.client_name3, s.client_name3_lng, s.address_ur3)
    ) names(language_id, name, extended_name, legal_address)
    WHERE num_nonnulls(names.name, names.extended_name, names.legal_address) <> 0
), actual_client_names AS (
    SELECT client."ClientIdOld", n."LanguageId", n."Name", n."ExtendedName", n."LegalAddress"
    FROM "ClientTranslations" n JOIN "Clients" client ON client."Id" = n."ClientId"
), expected_contact_names AS (
    SELECT s.contactid, names.*
    FROM albase_directory_t0.contacts s
    CROSS JOIN LATERAL (VALUES
        (1, s.prefix, s.first_name, s.middle_name, s.last_name, s.person),
        (2, s.prefix_eng, s.first_name_eng, s.middle_name_eng, s.last_name_eng, s.person_eng),
        (3, s.prefix_ukr, s.first_name_ukr, s.middle_name_ukr, s.last_name_ukr, s.person_ukr)
    ) names(language_id, salutation, first_name, middle_name, last_name, job_title)
    WHERE num_nonnulls(names.salutation, names.first_name, names.middle_name, names.last_name, names.job_title) <> 0
), actual_contact_names AS (
    SELECT contact."ContactIdOld", n."LanguageId", n."Salutation", n."FirstName", n."MiddleName", n."LastName", n."JobTitle"
    FROM "ContactTranslations" n JOIN "Contacts" contact ON contact."Id" = n."ContactId"
), differences(check_name, amount) AS (
    SELECT 'legacy keys', count(*) FROM (
        (SELECT * FROM source_keys EXCEPT ALL SELECT * FROM alb_keys)
        UNION ALL (SELECT * FROM alb_keys EXCEPT ALL SELECT * FROM source_keys)
    ) differences
    UNION ALL
    SELECT 'address object types', count(*) FROM address_objects place
    LEFT JOIN "AddressObjects" obj ON obj."Id" = place.id
    WHERE obj."ObjectType" IS DISTINCT FROM place.expected_type OR obj."IsDeleted"
    UNION ALL
    SELECT 'address object names', count(*) FROM (
        (SELECT * FROM expected_place_names EXCEPT ALL SELECT * FROM actual_place_names)
        UNION ALL (SELECT * FROM actual_place_names EXCEPT ALL SELECT * FROM expected_place_names)
    ) differences
    UNION ALL
    SELECT 'region country', count(*) FROM albase_directory_t0.region source
    JOIN "Regions" region ON region."RegionIdOld" = source.regionid
    JOIN "Countries" country ON country."Id" = region."CountryId"
    WHERE country."CountryIdOld" IS DISTINCT FROM source.countryid
    UNION ALL
    SELECT 'city links and type', count(*) FROM albase_directory_t0.city source
    JOIN "Cities" city ON city."CityIdOld" = source.cityid
    LEFT JOIN "Regions" region ON region."RegionIdOld" = NULLIF(source.regionid, 0)
    LEFT JOIN city_country guessed ON guessed.cityid = source.cityid
    LEFT JOIN "Countries" country ON country."CountryIdOld" = guessed.countryid
    LEFT JOIN type_names kind ON kind."Id" = city."CityTypeId"
    WHERE (city."RegionId", city."CountryId", kind."ObjectType", kind.name_ru, kind.name_en, kind.name_uk)
        IS DISTINCT FROM (region."Id", COALESCE(region."CountryId", country."Id"), 4, source.prefix, source.prefix2, source.prefix3)
    UNION ALL
    SELECT 'street links and type', count(*) FROM albase_directory_t0.streets source
    JOIN "Streets" street ON street."StreetIdOld" = source.streetid
    JOIN "Cities" city ON city."Id" = street."CityId"
    LEFT JOIN type_names kind ON kind."Id" = street."StreetTypeId"
    WHERE city."CityIdOld" IS DISTINCT FROM source.cityid
       OR CASE WHEN btrim(source.prefix) <> '' OR btrim(source.prefix2) <> '' OR btrim(source.prefix3) <> ''
               THEN (kind."ObjectType", kind.name_ru, kind.name_en, kind.name_uk)
                    IS DISTINCT FROM (6, source.prefix, source.prefix2, source.prefix3)
               ELSE street."StreetTypeId" IS NOT NULL END
    UNION ALL
    SELECT 'client address and geography', count(*) FROM client_address expected
    JOIN "Clients" client ON client."ClientIdOld" = expected.clientid
    LEFT JOIN "Addresses" address ON address."Id" = client."AddressId"
    WHERE address."Id" IS NULL OR (address."CountryId", address."RegionId", address."CityId", address."StreetId",
                                 address."House", address."ZipCode")
        IS DISTINCT FROM (expected.country_id, expected.region_id, expected.city_id, expected.street_id,
                          expected.house, expected.zipcode)
    UNION ALL
    SELECT 'addresses without a single client', count(*) FROM "Addresses" address
    LEFT JOIN "Clients" client ON client."AddressId" = address."Id" WHERE client."Id" IS NULL
    UNION ALL
    SELECT 'client parent, fields or audit', count(*) FROM albase_directory_t0.clients source
    JOIN "Clients" client ON client."ClientIdOld" = source.clientid
    CROSS JOIN albase_directory_t0.load_info load_info
    LEFT JOIN "Clients" parent ON parent."Id" = client."ParentId"
    LEFT JOIN "Users" author ON author."UserIdOld" = source.authorid
    LEFT JOIN "Users" editor ON editor."UserIdOld" = source.modifyed
    WHERE parent."ClientIdOld" IS DISTINCT FROM NULLIF(source.parentid, 0)
       OR (client."UsePrimaryAddressAsLegal", client."PreferredLanguageId", client."Code", client."RegistrationNumber",
           client."VatNumber", client."TaxNumber", client."CountryPhoneCode", client."AreaPhoneCode",
           client."Phone", client."AlternatePhone", client."Fax", client."AlternateFax", client."Email",
           client."Website", client."Notes", client."IsVip", client."IsBlacklisted", client."IsSupplier",
           client."IsDealer", client."IsCompetitor", client."IsBlocked", client."IsIso17025", client."IsSanctionsChecked",
           client."AuthorId", client."OwnerId", client."CreateTime", client."ModifyTime", client."IsDeleted")
       IS DISTINCT FROM (NOT source.use_address_ur, source.langid, source.code, source.edrpou,
                         source.vat_number, source.tax_number, source.country_phone, source.area_phone,
                         source.phone, source.phone2, source.fax, source.fax2, source.e_mail, source.www, source.notes,
                         source.flag_vip, source.flag_black, source.flag_supplier, source.flag_dealer,
                         source.is_competitor, source.blocked, source.iso17025, source.not_sanctions,
                         COALESCE(author."UserId", load_info.import_author_id),
                         COALESCE(editor."UserId", author."UserId", load_info.import_author_id),
                         COALESCE(source.create_date::timestamp AT TIME ZONE 'UTC', load_info.import_time),
                         COALESCE(COALESCE(source.modify_date, source.create_date)::timestamp AT TIME ZONE 'UTC', load_info.import_time),
                         false)
    UNION ALL
    SELECT 'contact client, fields or audit', count(*) FROM albase_directory_t0.contacts source
    JOIN "Contacts" contact ON contact."ContactIdOld" = source.contactid
    JOIN "Clients" client ON client."Id" = contact."ClientId"
    CROSS JOIN albase_directory_t0.load_info load_info
    LEFT JOIN "Users" author ON author."UserIdOld" = source.authorid
    LEFT JOIN "Users" editor ON editor."UserIdOld" = source.modifyed
    WHERE (client."ClientIdOld", contact."PreferredLanguageId", contact."PrintLanguageId",
           contact."Department", contact."Email", contact."Phone", contact."AlternatePhone",
           contact."MobilePhone", contact."AlternateMobilePhone", contact."HomePhone", contact."Fax",
           contact."AlternateFax", contact."BirthDate", contact."Notes", contact."IsBlacklisted",
           contact."AuthorId", contact."OwnerId", contact."CreateTime", contact."ModifyTime", contact."IsDeleted")
        IS DISTINCT FROM (source.clientid, source.langid, NULLIF(source.print_langid, 0),
                          source.department, source.e_mail, source.phone1, source.phone2,
                          source.mobile_phone, source.mobile_phone2, source.home_phone, source.fax1,
                          source.fax2, source.birsday, source.notes, source.black_list,
                          COALESCE(author."UserId", load_info.import_author_id),
                          COALESCE(editor."UserId", author."UserId", load_info.import_author_id),
                          COALESCE(source.create_date::timestamp AT TIME ZONE 'UTC', load_info.import_time),
                          COALESCE(COALESCE(source.modify_date, source.create_date)::timestamp AT TIME ZONE 'UTC', load_info.import_time),
                          false)
    UNION ALL
    SELECT 'address texts', count(*) FROM (
        (SELECT * FROM expected_address_texts EXCEPT ALL SELECT * FROM actual_address_texts)
        UNION ALL (SELECT * FROM actual_address_texts EXCEPT ALL SELECT * FROM expected_address_texts)
    ) differences
    UNION ALL
    SELECT 'client translations', count(*) FROM (
        (SELECT * FROM expected_client_names EXCEPT ALL SELECT * FROM actual_client_names)
        UNION ALL (SELECT * FROM actual_client_names EXCEPT ALL SELECT * FROM expected_client_names)
    ) differences
    UNION ALL
    SELECT 'contact translations', count(*) FROM (
        (SELECT * FROM expected_contact_names EXCEPT ALL SELECT * FROM actual_contact_names)
        UNION ALL (SELECT * FROM actual_contact_names EXCEPT ALL SELECT * FROM expected_contact_names)
    ) differences
    UNION ALL
    SELECT 'historical users without a profile', count(*) FROM albase_directory_t0.users legacy
    LEFT JOIN "Users" target ON target."UserIdOld" = legacy.userid WHERE target."UserId" IS NULL
)
SELECT COALESCE(sum(amount), 0) = 0 AS consistent,
       COALESCE(string_agg(format('%s=%s', check_name, amount), ', ') FILTER (WHERE amount <> 0), '0') AS discrepancy_summary
FROM differences \gset

\if :consistent
\echo T0 reconciliation mismatch count: :discrepancy_summary
\else
\echo T0 reconciliation mismatches: :discrepancy_summary
DO $$ BEGIN RAISE EXCEPTION 'T0 reconciliation failed.'; END $$;
\endif

SELECT source_db, target_db, capture_started_at, capture_finished_at, target_migration
FROM albase_directory_t0.load_info;

SELECT 'countries' AS dataset, count(*) AS rows FROM "Countries"
UNION ALL SELECT 'regions', count(*) FROM "Regions"
UNION ALL SELECT 'cities', count(*) FROM "Cities"
UNION ALL SELECT 'streets', count(*) FROM "Streets"
UNION ALL SELECT 'city types', count(*) FROM "AddressObjects" WHERE "ObjectType" = 4
UNION ALL SELECT 'street types', count(*) FROM "AddressObjects" WHERE "ObjectType" = 6
UNION ALL SELECT 'all address objects', count(*) FROM "AddressObjects"
UNION ALL SELECT 'address object names', count(*) FROM "AddressObjectNames"
UNION ALL SELECT 'client addresses', count(*) FROM "Addresses"
UNION ALL SELECT 'address texts', count(*) FROM "AddressTexts"
UNION ALL SELECT 'clients', count(*) FROM "Clients"
UNION ALL SELECT 'client translations', count(*) FROM "ClientTranslations"
UNION ALL SELECT 'contacts', count(*) FROM "Contacts"
UNION ALL SELECT 'contact translations', count(*) FROM "ContactTranslations"
UNION ALL SELECT 'historical user profiles', count(*) FROM albase_directory_t0.users
UNION ALL SELECT 'archived cities', count(*) FROM albase_directory_t0.deleted_city
UNION ALL SELECT 'archived clients', count(*) FROM albase_directory_t0.deleted_clients
UNION ALL SELECT 'archived contacts', count(*) FROM albase_directory_t0.deleted_contacts;

\if :dry_run
ROLLBACK;
\else
COMMIT;
\endif
