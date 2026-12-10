-- Initial, repeatable load of the operational Price List. Run with psql.
\set ON_ERROR_STOP on
\set russian 1
\set ukrainian 3
BEGIN;
SET LOCAL search_path TO pg_catalog, public;
SET LOCAL lock_timeout = '15s';
SELECT current_database() = :'target_db' AND current_database() <> :'source_db'
   AND to_regclass('public."PriceProducts"') IS NOT NULL AS correct_target \gset
\if :correct_target
\else
DO $$ BEGIN RAISE EXCEPTION 'Connect to the intended migrated Alb database'; END $$;
\endif

SELECT pg_advisory_xact_lock(hashtext('alb_price_list_import'), hashtext(current_database()));
SELECT NOT EXISTS (SELECT FROM pg_extension WHERE extname='postgres_fdw') AS created_fdw \gset
CREATE EXTENSION IF NOT EXISTS postgres_fdw WITH SCHEMA public;
CREATE SERVER alb_price_source FOREIGN DATA WRAPPER postgres_fdw
    OPTIONS (dbname :'source_db', options '-c default_transaction_read_only=on');
CREATE USER MAPPING FOR CURRENT_USER SERVER alb_price_source OPTIONS (user 'postgres');
CREATE SCHEMA price_source;
IMPORT FOREIGN SCHEMA public LIMIT TO (curr_names, suppliers, units, tax_codes, pl_groups,
    price_list, price_list_bundles, price_weights, price_list_brokers)
    FROM SERVER alb_price_source INTO price_source;

-- Materialize once. All FDW reads use one remote transaction snapshot.
CREATE TEMP TABLE price_product_source ON COMMIT DROP AS TABLE price_source.price_list;
CREATE UNIQUE INDEX ON price_product_source (productid);
ANALYZE price_product_source;

-- Compare every projected field, including NULL, after insert. Replays detect conflicting edits.
CREATE FUNCTION pg_temp.load_price_table(target_name text, key_columns text[])
RETURNS void LANGUAGE plpgsql AS $$
DECLARE
    incoming regclass := 'pg_temp.price_incoming'::regclass;
    target regclass := format('public.%I', target_name)::regclass;
    columns text;
    source_fields text;
    target_fields text;
    key_match text;
    different boolean;
    written bigint;
    id_sequence regclass;
    next_id bigint;
    max_id bigint;
BEGIN
    SELECT string_agg(format('%I', attname), ', ' ORDER BY attnum),
           string_agg(format('s.%I', attname), ', ' ORDER BY attnum),
           string_agg(format('t.%I', attname), ', ' ORDER BY attnum)
      INTO columns, source_fields, target_fields
    FROM pg_attribute WHERE attrelid=incoming AND attnum>0 AND NOT attisdropped;
    SELECT string_agg(format('t.%1$I=s.%1$I', key), ' AND ') INTO key_match FROM unnest(key_columns) AS key;
    EXECUTE format('LOCK TABLE %s IN SHARE ROW EXCLUSIVE MODE', target);
    EXECUTE format('INSERT INTO %s (%s) SELECT %s FROM %s ON CONFLICT DO NOTHING',
                   target, columns, columns, incoming);
    GET DIAGNOSTICS written = ROW_COUNT;
    EXECUTE format('SELECT EXISTS (
        SELECT FROM %s s LEFT JOIN %s t ON %s
        WHERE t.%I IS NULL OR ROW(%s) IS DISTINCT FROM ROW(%s))',
        incoming, target, key_match, key_columns[1], source_fields, target_fields) INTO different;
    IF different THEN
        RAISE EXCEPTION 'Target % differs from the Price List source snapshot', target;
    END IF;
    IF written > 0 AND key_columns = ARRAY['Id'] THEN
        id_sequence := pg_get_serial_sequence(target::text, 'Id')::regclass;
        EXECUTE format('SELECT last_value + is_called::int FROM %s', id_sequence) INTO next_id;
        EXECUTE format('SELECT max("Id") FROM %s', target) INTO max_id;
        IF next_id <= max_id THEN
            EXECUTE format('ALTER SEQUENCE %s RESTART WITH %s', id_sequence, max_id + 1);
        END IF;
    END IF;
    RAISE NOTICE '%: % inserted, all source values checked', target_name, written;
    DROP TABLE pg_temp.price_incoming;
END $$;

CREATE TEMP TABLE price_incoming ON COMMIT DROP AS
SELECT
    c.currencyid AS "Id",
    c.curr_abbr AS "Abbreviation",
    c.curr_name AS "Name",
    c.curr_char AS "Symbol"
FROM price_source.curr_names c;
SELECT pg_temp.load_price_table('PriceCurrencies', ARRAY['Id']);

CREATE TEMP TABLE price_incoming ON COMMIT DROP AS
SELECT
    s.supplierid AS "Id",
    s.supplier AS "Code",
    s.full_name AS "Name",
    s.address AS "Address",
    s.phones AS "Phones",
    s.faxes AS "Faxes",
    s.e_mail AS "Email",
    s.contact AS "Contact",
    s.contact_email AS "ContactEmail",
    s.max_discount AS "MaximumDiscount",
    s.supplier_cond AS "SupplyTerms",
    s.days_supply AS "SupplyDays",
    s.payment_cond AS "PaymentTerms",
    s.taxes AS "Taxes",
    s.price_coefficient AS "PriceCoefficient",
    s.price_date AS "PriceDate",
    s.is_maker AS "IsManufacturer",
    s.currencyid AS "LegacyCurrencyId",
    c.currencyid AS "CurrencyId",
    s.www AS "Website",
    s.notes AS "Notes"
FROM price_source.suppliers s LEFT JOIN price_source.curr_names c USING (currencyid);
SELECT pg_temp.load_price_table('PriceSuppliers', ARRAY['Id']);

CREATE TEMP TABLE price_incoming ON COMMIT DROP AS
SELECT
    s.supplierid AS "SupplierId",
    tr.lang AS "LanguageId",
    tr.name AS "Name",
    tr.address AS "Address"
FROM price_source.suppliers s CROSS JOIN LATERAL (VALUES
    (:russian, s.full_name_rus, s.address_rus), (:ukrainian, s.full_name_ukr, s.address_ukr)
) tr(lang, name, address) WHERE tr.name IS NOT NULL OR tr.address IS NOT NULL;
SELECT pg_temp.load_price_table('PriceSupplierTranslations', ARRAY['SupplierId', 'LanguageId']);

CREATE TEMP TABLE price_incoming ON COMMIT DROP AS
SELECT
    u.unitid AS "Id",
    u.unit_eng AS "Name"
FROM price_source.units u;
SELECT pg_temp.load_price_table('PriceUnits', ARRAY['Id']);

CREATE TEMP TABLE price_incoming ON COMMIT DROP AS
SELECT
    u.unitid AS "UnitId",
    tr.lang AS "LanguageId",
    tr.name AS "Name"
FROM price_source.units u CROSS JOIN LATERAL (VALUES
    (:russian, u.unit_rus), (:ukrainian, u.unit_ukr)
) tr(lang, name) WHERE tr.name IS NOT NULL;
SELECT pg_temp.load_price_table('PriceUnitTranslations', ARRAY['UnitId', 'LanguageId']);

CREATE TEMP TABLE price_incoming ON COMMIT DROP AS
SELECT
    t.taxcodeid AS "Id",
    t.code_descr AS "Description",
    t.tnvd_code AS "Code",
    t.tax_proc AS "DutyPercent",
    t.add_actions AS "AdditionalActions",
    t.iscritical AS "IsCritical"
FROM price_source.tax_codes t;
SELECT pg_temp.load_price_table('PriceTaxCodes', ARRAY['Id']);

CREATE TEMP TABLE price_incoming ON COMMIT DROP AS
SELECT
    g.pl_id AS "Id",
    g.supplierid AS "SupplierId",
    g.g_name AS "Name",
    g.pl AS "ProductLine",
    g.discount AS "Discount",
    g.min_profit AS "MinimumProfit",
    g.parentid AS "LegacyParentId",
    parent.pl_id AS "ParentId",
    g.vat AS "Vat",
    g.consum AS "IsConsumable",
    g.icb_discount AS "IcbDiscount",
    g.extra_charge AS "ExtraCharge",
    g.is_bundle_group AS "IsBundleGroup",
    g.special_rules AS "SpecialRules"
FROM price_source.pl_groups g LEFT JOIN price_source.pl_groups parent ON parent.pl_id=nullif(g.parentid,0);
SELECT pg_temp.load_price_table('PriceGroups', ARRAY['Id']);

CREATE TEMP TABLE price_incoming ON COMMIT DROP AS
SELECT
    p.prodid AS "Id",
    p.productid AS "Code",
    p.articul AS "Article",
    p.original_id AS "OriginalCode",
    p.supplierid AS "SupplierId",
    p.pl_id AS "GroupId",
    p.currencyid AS "CurrencyId",
    p.price_base AS "BasePrice",
    p.price_special AS "SpecialPrice",
    p.price_cip AS "CipPrice",
    p.price_net AS "NetPrice",
    p.date_price AS "PriceDate",
    p.prev_price_base AS "PreviousBasePrice",
    p.prev_date_price AS "PreviousPriceDate",
    p.discount AS "Discount",
    p.icb_discount AS "IcbDiscount",
    p.extra_charge AS "ExtraCharge",
    p.min_profit AS "MinimumProfit",
    p.inherit_disc AS "InheritDiscount",
    p.inherit_icb_disc AS "InheritIcbDiscount",
    p.inherit_extra_ch AS "InheritExtraCharge",
    p.price_on_call AS "PriceOnCall",
    p.closed AS "IsClosed",
    p.is_import AS "IsImport",
    p.is_bundle AS "IsBundle",
    p.is_service AS "IsService",
    p.pl AS "ProductLine",
    p.short_descr AS "ShortDescription",
    p.long_descr AS "LongDescription",
    p.current_short_descr AS "CurrentShortDescription",
    p.current_long_descr AS "CurrentLongDescription",
    p.use_current_descr AS "UseCurrentDescription",
    p.details AS "Details",
    p.tax AS "DutyPercent",
    p.taxcodeid AS "LegacyTaxCodeId",
    t.taxcodeid AS "TaxCodeId",
    p.unitid AS "UnitId",
    p.coo AS "LegacyCountryId",
    c."Id" AS "CountryId",
    p.need_check AS "NeedsCheck",
    p.blocked AS "IsBlocked",
    p.u_price_base AS "BasePriceEditorId",
    p.u_price_special AS "SpecialPriceEditorId",
    p.u_discount AS "DiscountEditorId",
    p.u_icb_discount AS "IcbDiscountEditorId",
    p.u_extra_charge AS "ExtraChargeEditorId",
    p.u_closed AS "ClosedEditorId",
    p.u_currencyid AS "CurrencyEditorId",
    p.u_tax AS "DutyEditorId",
    p.u_taxcodeid AS "TaxCodeEditorId",
    p.u_short_descr AS "ShortDescriptionEditorId",
    p.u_current_short_descr AS "CurrentDescriptionEditorId"
FROM price_product_source p
LEFT JOIN price_source.tax_codes t USING (taxcodeid)
LEFT JOIN public."Countries" c ON c."CountryIdOld"=nullif(p.coo,0);
SELECT pg_temp.load_price_table('PriceProducts', ARRAY['Id']);

CREATE TEMP TABLE price_incoming ON COMMIT DROP AS
SELECT
    p.prodid AS "ProductId",
    tr.lang AS "LanguageId",
    tr.short_text AS "ShortDescription",
    tr.long_text AS "LongDescription",
    tr.editor AS "ShortDescriptionEditorId"
FROM price_product_source p CROSS JOIN LATERAL (VALUES
    (:russian, p.short_descr_rus, p.long_descr_rus, p.u_short_descr_rus),
    (:ukrainian, p.short_descr_ukr, p.long_descr_ukr, p.u_short_descr_ukr)
) tr(lang, short_text, long_text, editor) WHERE tr.short_text IS NOT NULL OR tr.long_text IS NOT NULL OR tr.editor IS NOT NULL;
SELECT pg_temp.load_price_table('PriceProductTranslations', ARRAY['ProductId', 'LanguageId']);

CREATE TEMP TABLE price_incoming ON COMMIT DROP AS
SELECT
    b.bundleid AS "Id",
    parent.prodid AS "BundleProductId",
    child.prodid AS "ChildProductId",
    b.child_productid AS "LegacyChildCode"
FROM price_source.price_list_bundles b
LEFT JOIN price_product_source parent ON parent.productid=b.productid
LEFT JOIN price_product_source child ON child.productid=b.child_productid;
SELECT pg_temp.load_price_table('PriceBundleComponents', ARRAY['Id']);

CREATE TEMP TABLE price_incoming ON COMMIT DROP AS
SELECT
    w.weightid AS "Id",
    p.prodid AS "ProductId",
    w.productid AS "LegacyProductCode",
    w.weight AS "Weight"
FROM price_source.price_weights w LEFT JOIN price_product_source p ON p.productid=w.productid;
SELECT pg_temp.load_price_table('PriceWeights', ARRAY['Id']);

CREATE TEMP TABLE price_incoming ON COMMIT DROP AS
SELECT
    b.plbrokerid AS "Id",
    nullif(b.supplierid,0) AS "SupplierId",
    b.userid AS "LegacyUserId",
    u."UserId" AS "UserId"
FROM price_source.price_list_brokers b LEFT JOIN public."Users" u ON u."UserIdOld"=b.userid;
SELECT pg_temp.load_price_table('PriceBrokerAssignments', ARRAY['Id']);

DROP FUNCTION pg_temp.load_price_table(text, text[]);
DROP FOREIGN TABLE price_source.curr_names, price_source.suppliers, price_source.units, price_source.tax_codes,
    price_source.pl_groups, price_source.price_list, price_source.price_list_bundles,
    price_source.price_weights, price_source.price_list_brokers;
DROP SCHEMA price_source;
DROP USER MAPPING FOR CURRENT_USER SERVER alb_price_source;
DROP SERVER alb_price_source;
\if :created_fdw
DROP EXTENSION postgres_fdw;
\endif
COMMIT;
