using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ALB.DataModel.Migrations
{
    /// <inheritdoc />
    public partial class AddressClientsContacts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Addresses_Cities_CityId",
                table: "Addresses");

            migrationBuilder.DropForeignKey(
                name: "FK_Addresses_Countries_CountryId",
                table: "Addresses");

            migrationBuilder.DropForeignKey(
                name: "FK_Addresses_Regions_RegionId",
                table: "Addresses");

            migrationBuilder.DropForeignKey(
                name: "FK_Addresses_Streets_StreetId",
                table: "Addresses");

            migrationBuilder.DropForeignKey(
                name: "FK_Cities_Countries_CountryId",
                table: "Cities");

            migrationBuilder.DropForeignKey(
                name: "FK_Cities_Regions_RegionId",
                table: "Cities");

            migrationBuilder.DropForeignKey(
                name: "FK_Regions_Countries_CountryId",
                table: "Regions");

            migrationBuilder.DropForeignKey(
                name: "FK_Streets_AddressObjects_StreetTypeId",
                table: "Streets");

            migrationBuilder.DropForeignKey(
                name: "FK_Streets_Cities_CityId",
                table: "Streets");

            migrationBuilder.DropIndex(
                name: "IX_AddressObjectNames_AddressObjectId",
                table: "AddressObjectNames");

            migrationBuilder.AlterColumn<int>(
                name: "UserIdOld",
                table: "Users",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValueSql: "0");

            migrationBuilder.AddColumn<string>(
                name: "IdentityUserId",
                table: "Users",
                type: "text",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Culture",
                table: "Users",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                defaultValueSql: "''",
                oldClrType: typeof(string),
                oldType: "character varying(5)",
                oldMaxLength: 5,
                oldDefaultValueSql: "''");

            migrationBuilder.AlterColumn<int>(
                name: "StreetIdOld",
                table: "Streets",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValueSql: "0");

            migrationBuilder.AlterColumn<int>(
                name: "RegionIdOld",
                table: "Regions",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValueSql: "0");

            migrationBuilder.AlterColumn<string>(
                name: "PhoneCode",
                table: "Countries",
                type: "character varying(4)",
                maxLength: 4,
                nullable: false,
                defaultValueSql: "''",
                oldClrType: typeof(string),
                oldType: "character varying(3)",
                oldMaxLength: 3,
                oldDefaultValueSql: "''");

            migrationBuilder.AlterColumn<int>(
                name: "CountryIdOld",
                table: "Countries",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValueSql: "0");

            migrationBuilder.AlterColumn<Guid>(
                name: "RegionId",
                table: "Cities",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<Guid>(
                name: "CountryId",
                table: "Cities",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<int>(
                name: "CityIdOld",
                table: "Cities",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValueSql: "0");

            migrationBuilder.AddColumn<int>(
                name: "PrimaryLanguageId",
                table: "AddressObjects",
                type: "integer",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AlterColumn<string>(
                name: "House",
                table: "Addresses",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValueSql: "''",
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldDefaultValueSql: "''");

            migrationBuilder.AlterColumn<Guid>(
                name: "CountryId",
                table: "Addresses",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<Guid>(
                name: "CityId",
                table: "Addresses",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddColumn<int>(
                name: "PrimaryLanguageId",
                table: "Addresses",
                type: "integer",
                nullable: false,
                defaultValue: 1);

            // В прежней схеме 0 означал отсутствие исходного ключа. NULL допускает несколько новых записей.
            migrationBuilder.Sql("""
                UPDATE "Users" SET "UserIdOld" = NULL WHERE "UserIdOld" = 0;
                UPDATE "Countries" SET "CountryIdOld" = NULL WHERE "CountryIdOld" = 0;
                UPDATE "Regions" SET "RegionIdOld" = NULL WHERE "RegionIdOld" = 0;
                UPDATE "Cities" SET "CityIdOld" = NULL WHERE "CityIdOld" = 0;
                UPDATE "Streets" SET "StreetIdOld" = NULL WHERE "StreetIdOld" = 0;
                """);

            migrationBuilder.CreateTable(
                name: "AddressTexts",
                columns: table => new
                {
                    AddressId = table.Column<Guid>(type: "uuid", nullable: false),
                    LanguageId = table.Column<int>(type: "integer", nullable: false),
                    Text = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AddressTexts", x => new { x.AddressId, x.LanguageId });
                    table.ForeignKey(
                        name: "FK_AddressTexts_Addresses_AddressId",
                        column: x => x.AddressId,
                        principalTable: "Addresses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AddressTexts_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Languages",
                        principalColumn: "LanguageId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Clients",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    ClientIdOld = table.Column<int>(type: "integer", nullable: true),
                    ParentId = table.Column<Guid>(type: "uuid", nullable: true),
                    AddressId = table.Column<Guid>(type: "uuid", nullable: true),
                    UsePrimaryAddressAsLegal = table.Column<bool>(type: "boolean", nullable: false),
                    PreferredLanguageId = table.Column<int>(type: "integer", nullable: false),
                    Code = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    RegistrationNumber = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    VatNumber = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: true),
                    TaxNumber = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    CountryPhoneCode = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    AreaPhoneCode = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true),
                    Phone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    AlternatePhone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    Fax = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    AlternateFax = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    Email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    Website = table.Column<string>(type: "text", nullable: true),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    IsVip = table.Column<bool>(type: "boolean", nullable: false),
                    IsBlacklisted = table.Column<bool>(type: "boolean", nullable: false),
                    IsSupplier = table.Column<bool>(type: "boolean", nullable: false),
                    IsDealer = table.Column<bool>(type: "boolean", nullable: false),
                    IsCompetitor = table.Column<bool>(type: "boolean", nullable: false),
                    IsBlocked = table.Column<bool>(type: "boolean", nullable: false),
                    IsIso17025 = table.Column<bool>(type: "boolean", nullable: false),
                    IsSanctionsChecked = table.Column<bool>(type: "boolean", nullable: false),
                    AuthorId = table.Column<Guid>(type: "uuid", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    ModifyTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clients", x => x.Id);
                    table.CheckConstraint("CK_Clients_ParentIsDifferent", "\"ParentId\" <> \"Id\"");
                    table.ForeignKey(
                        name: "FK_Clients_Addresses_AddressId",
                        column: x => x.AddressId,
                        principalTable: "Addresses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Clients_Clients_ParentId",
                        column: x => x.ParentId,
                        principalTable: "Clients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Clients_Languages_PreferredLanguageId",
                        column: x => x.PreferredLanguageId,
                        principalTable: "Languages",
                        principalColumn: "LanguageId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Clients_Users_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Clients_Users_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ClientTranslations",
                columns: table => new
                {
                    ClientId = table.Column<Guid>(type: "uuid", nullable: false),
                    LanguageId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: true),
                    ExtendedName = table.Column<string>(type: "text", nullable: true),
                    LegalAddress = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientTranslations", x => new { x.ClientId, x.LanguageId });
                    table.ForeignKey(
                        name: "FK_ClientTranslations_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ClientTranslations_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Languages",
                        principalColumn: "LanguageId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Contacts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    ContactIdOld = table.Column<int>(type: "integer", nullable: true),
                    ClientId = table.Column<Guid>(type: "uuid", nullable: false),
                    PreferredLanguageId = table.Column<int>(type: "integer", nullable: false),
                    PrintLanguageId = table.Column<int>(type: "integer", nullable: true),
                    Department = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    Phone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    AlternatePhone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    MobilePhone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    AlternateMobilePhone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    HomePhone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    Fax = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    AlternateFax = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    BirthDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    IsBlacklisted = table.Column<bool>(type: "boolean", nullable: false),
                    AuthorId = table.Column<Guid>(type: "uuid", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    ModifyTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contacts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Contacts_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Contacts_Languages_PreferredLanguageId",
                        column: x => x.PreferredLanguageId,
                        principalTable: "Languages",
                        principalColumn: "LanguageId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Contacts_Languages_PrintLanguageId",
                        column: x => x.PrintLanguageId,
                        principalTable: "Languages",
                        principalColumn: "LanguageId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Contacts_Users_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Contacts_Users_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ContactTranslations",
                columns: table => new
                {
                    ContactId = table.Column<Guid>(type: "uuid", nullable: false),
                    LanguageId = table.Column<int>(type: "integer", nullable: false),
                    Salutation = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    FirstName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    MiddleName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    LastName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    JobTitle = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactTranslations", x => new { x.ContactId, x.LanguageId });
                    table.ForeignKey(
                        name: "FK_ContactTranslations_Contacts_ContactId",
                        column: x => x.ContactId,
                        principalTable: "Contacts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ContactTranslations_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Languages",
                        principalColumn: "LanguageId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Users_IdentityUserId",
                table: "Users",
                column: "IdentityUserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_UserIdOld",
                table: "Users",
                column: "UserIdOld",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Users_IdentityUserId_NotBlank",
                table: "Users",
                sql: "\"IdentityUserId\" IS NULL OR btrim(\"IdentityUserId\") <> ''");

            migrationBuilder.CreateIndex(
                name: "IX_Streets_StreetIdOld",
                table: "Streets",
                column: "StreetIdOld",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Regions_RegionIdOld",
                table: "Regions",
                column: "RegionIdOld",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Countries_CountryIdOld",
                table: "Countries",
                column: "CountryIdOld",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cities_CityIdOld",
                table: "Cities",
                column: "CityIdOld",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cities_Zipcode",
                table: "Cities",
                column: "Zipcode");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Cities_RegionRequiresCountry",
                table: "Cities",
                sql: "\"RegionId\" IS NULL OR \"CountryId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AddressObjects_PrimaryLanguageId",
                table: "AddressObjects",
                column: "PrimaryLanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_AddressObjectNames_AddressObjectId_LanguageId",
                table: "AddressObjectNames",
                columns: new[] { "AddressObjectId", "LanguageId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AddressObjectNames_LanguageId",
                table: "AddressObjectNames",
                column: "LanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_Addresses_PrimaryLanguageId",
                table: "Addresses",
                column: "PrimaryLanguageId");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Addresses_StreetRequiresCity",
                table: "Addresses",
                sql: "\"StreetId\" IS NULL OR \"CityId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AddressTexts_LanguageId",
                table: "AddressTexts",
                column: "LanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_Clients_AddressId",
                table: "Clients",
                column: "AddressId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Clients_AuthorId",
                table: "Clients",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_Clients_ClientIdOld",
                table: "Clients",
                column: "ClientIdOld",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Clients_OwnerId",
                table: "Clients",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_Clients_ParentId",
                table: "Clients",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_Clients_PreferredLanguageId",
                table: "Clients",
                column: "PreferredLanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientTranslations_LanguageId",
                table: "ClientTranslations",
                column: "LanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_AuthorId",
                table: "Contacts",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_ClientId",
                table: "Contacts",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_ContactIdOld",
                table: "Contacts",
                column: "ContactIdOld",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_OwnerId",
                table: "Contacts",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_PreferredLanguageId",
                table: "Contacts",
                column: "PreferredLanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_PrintLanguageId",
                table: "Contacts",
                column: "PrintLanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_ContactTranslations_LanguageId",
                table: "ContactTranslations",
                column: "LanguageId");

            migrationBuilder.AddForeignKey(
                name: "FK_Addresses_Cities_CityId",
                table: "Addresses",
                column: "CityId",
                principalTable: "Cities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Addresses_Countries_CountryId",
                table: "Addresses",
                column: "CountryId",
                principalTable: "Countries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Addresses_Languages_PrimaryLanguageId",
                table: "Addresses",
                column: "PrimaryLanguageId",
                principalTable: "Languages",
                principalColumn: "LanguageId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Addresses_Regions_RegionId",
                table: "Addresses",
                column: "RegionId",
                principalTable: "Regions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Addresses_Streets_StreetId",
                table: "Addresses",
                column: "StreetId",
                principalTable: "Streets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AddressObjectNames_Languages_LanguageId",
                table: "AddressObjectNames",
                column: "LanguageId",
                principalTable: "Languages",
                principalColumn: "LanguageId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AddressObjects_Languages_PrimaryLanguageId",
                table: "AddressObjects",
                column: "PrimaryLanguageId",
                principalTable: "Languages",
                principalColumn: "LanguageId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Cities_Countries_CountryId",
                table: "Cities",
                column: "CountryId",
                principalTable: "Countries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Cities_Regions_RegionId",
                table: "Cities",
                column: "RegionId",
                principalTable: "Regions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Regions_Countries_CountryId",
                table: "Regions",
                column: "CountryId",
                principalTable: "Countries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Streets_AddressObjects_StreetTypeId",
                table: "Streets",
                column: "StreetTypeId",
                principalTable: "AddressObjects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Streets_Cities_CityId",
                table: "Streets",
                column: "CityId",
                principalTable: "Cities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            // Составные ключи с Id и полем производного типа задаём в PostgreSQL из-за отображения TPT.
            // Совпадение пары проверяется, когда заполнены обе ссылки.
            migrationBuilder.Sql("""
                CREATE UNIQUE INDEX "UX_Regions_Id_CountryId" ON "Regions" ("Id", "CountryId");
                CREATE UNIQUE INDEX "UX_Cities_Id_CountryId" ON "Cities" ("Id", "CountryId");
                CREATE UNIQUE INDEX "UX_Cities_Id_RegionId" ON "Cities" ("Id", "RegionId");
                CREATE UNIQUE INDEX "UX_Streets_Id_CityId" ON "Streets" ("Id", "CityId");

                ALTER TABLE "Cities" ADD CONSTRAINT "FK_Cities_RegionCountry"
                    FOREIGN KEY ("RegionId", "CountryId") REFERENCES "Regions" ("Id", "CountryId");
                ALTER TABLE "Addresses"
                    ADD CONSTRAINT "FK_Addresses_RegionCountry"
                        FOREIGN KEY ("RegionId", "CountryId") REFERENCES "Regions" ("Id", "CountryId"),
                    ADD CONSTRAINT "FK_Addresses_CityCountry"
                        FOREIGN KEY ("CityId", "CountryId") REFERENCES "Cities" ("Id", "CountryId"),
                    ADD CONSTRAINT "FK_Addresses_CityRegion"
                        FOREIGN KEY ("CityId", "RegionId") REFERENCES "Cities" ("Id", "RegionId"),
                    ADD CONSTRAINT "FK_Addresses_StreetCity"
                        FOREIGN KEY ("StreetId", "CityId") REFERENCES "Streets" ("Id", "CityId");
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Прерываем откат, если сужение полей или удаление новых таблиц приведёт к потере данных.
            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    IF EXISTS (SELECT 1 FROM "Clients")
                        OR EXISTS (SELECT 1 FROM "Contacts")
                        OR EXISTS (SELECT 1 FROM "AddressTexts")
                        OR EXISTS (SELECT 1 FROM "Users" WHERE "IdentityUserId" IS NOT NULL OR length("Culture") > 5)
                        OR EXISTS (SELECT 1 FROM "Addresses" WHERE "CountryId" IS NULL OR "CityId" IS NULL
                            OR length("House") > 10 OR "PrimaryLanguageId" <> 1)
                        OR EXISTS (SELECT 1 FROM "Cities" WHERE "CountryId" IS NULL OR "RegionId" IS NULL)
                        OR EXISTS (SELECT 1 FROM "AddressObjects" WHERE "PrimaryLanguageId" <> 1)
                        OR EXISTS (SELECT 1 FROM "Countries" WHERE length("PhoneCode") > 3) THEN
                        RAISE EXCEPTION 'The previous schema cannot retain the directory data. Restore a backup or migrate the data before downgrading.';
                    END IF;
                END $$;

                ALTER TABLE "Addresses"
                    DROP CONSTRAINT "FK_Addresses_RegionCountry",
                    DROP CONSTRAINT "FK_Addresses_CityCountry",
                    DROP CONSTRAINT "FK_Addresses_CityRegion",
                    DROP CONSTRAINT "FK_Addresses_StreetCity";
                ALTER TABLE "Cities" DROP CONSTRAINT "FK_Cities_RegionCountry";
                DROP INDEX "UX_Streets_Id_CityId", "UX_Cities_Id_RegionId",
                    "UX_Cities_Id_CountryId", "UX_Regions_Id_CountryId";
                """);

            migrationBuilder.AlterColumn<string>(
                name: "Culture",
                table: "Users",
                type: "character varying(5)",
                maxLength: 5,
                nullable: false,
                defaultValueSql: "''",
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldDefaultValueSql: "''");

            migrationBuilder.DropForeignKey(
                name: "FK_Addresses_Cities_CityId",
                table: "Addresses");

            migrationBuilder.DropForeignKey(
                name: "FK_Addresses_Countries_CountryId",
                table: "Addresses");

            migrationBuilder.DropForeignKey(
                name: "FK_Addresses_Languages_PrimaryLanguageId",
                table: "Addresses");

            migrationBuilder.DropForeignKey(
                name: "FK_Addresses_Regions_RegionId",
                table: "Addresses");

            migrationBuilder.DropForeignKey(
                name: "FK_Addresses_Streets_StreetId",
                table: "Addresses");

            migrationBuilder.DropForeignKey(
                name: "FK_AddressObjectNames_Languages_LanguageId",
                table: "AddressObjectNames");

            migrationBuilder.DropForeignKey(
                name: "FK_AddressObjects_Languages_PrimaryLanguageId",
                table: "AddressObjects");

            migrationBuilder.DropForeignKey(
                name: "FK_Cities_Countries_CountryId",
                table: "Cities");

            migrationBuilder.DropForeignKey(
                name: "FK_Cities_Regions_RegionId",
                table: "Cities");

            migrationBuilder.DropForeignKey(
                name: "FK_Regions_Countries_CountryId",
                table: "Regions");

            migrationBuilder.DropForeignKey(
                name: "FK_Streets_AddressObjects_StreetTypeId",
                table: "Streets");

            migrationBuilder.DropForeignKey(
                name: "FK_Streets_Cities_CityId",
                table: "Streets");

            migrationBuilder.DropTable(
                name: "AddressTexts");

            migrationBuilder.DropTable(
                name: "ClientTranslations");

            migrationBuilder.DropTable(
                name: "ContactTranslations");

            migrationBuilder.DropTable(
                name: "Contacts");

            migrationBuilder.DropTable(
                name: "Clients");

            migrationBuilder.DropIndex(
                name: "IX_Users_IdentityUserId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_UserIdOld",
                table: "Users");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Users_IdentityUserId_NotBlank",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Streets_StreetIdOld",
                table: "Streets");

            migrationBuilder.DropIndex(
                name: "IX_Regions_RegionIdOld",
                table: "Regions");

            migrationBuilder.DropIndex(
                name: "IX_Countries_CountryIdOld",
                table: "Countries");

            migrationBuilder.DropIndex(
                name: "IX_Cities_CityIdOld",
                table: "Cities");

            migrationBuilder.DropIndex(
                name: "IX_Cities_Zipcode",
                table: "Cities");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Cities_RegionRequiresCountry",
                table: "Cities");

            migrationBuilder.DropIndex(
                name: "IX_AddressObjects_PrimaryLanguageId",
                table: "AddressObjects");

            migrationBuilder.DropIndex(
                name: "IX_AddressObjectNames_AddressObjectId_LanguageId",
                table: "AddressObjectNames");

            migrationBuilder.DropIndex(
                name: "IX_AddressObjectNames_LanguageId",
                table: "AddressObjectNames");

            migrationBuilder.DropIndex(
                name: "IX_Addresses_PrimaryLanguageId",
                table: "Addresses");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Addresses_StreetRequiresCity",
                table: "Addresses");

            migrationBuilder.DropColumn(
                name: "IdentityUserId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "PrimaryLanguageId",
                table: "AddressObjects");

            migrationBuilder.DropColumn(
                name: "PrimaryLanguageId",
                table: "Addresses");

            migrationBuilder.AlterColumn<int>(
                name: "UserIdOld",
                table: "Users",
                type: "integer",
                nullable: false,
                defaultValueSql: "0",
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "StreetIdOld",
                table: "Streets",
                type: "integer",
                nullable: false,
                defaultValueSql: "0",
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RegionIdOld",
                table: "Regions",
                type: "integer",
                nullable: false,
                defaultValueSql: "0",
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PhoneCode",
                table: "Countries",
                type: "character varying(3)",
                maxLength: 3,
                nullable: false,
                defaultValueSql: "''",
                oldClrType: typeof(string),
                oldType: "character varying(4)",
                oldMaxLength: 4,
                oldDefaultValueSql: "''");

            migrationBuilder.AlterColumn<int>(
                name: "CountryIdOld",
                table: "Countries",
                type: "integer",
                nullable: false,
                defaultValueSql: "0",
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "RegionId",
                table: "Cities",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "CountryId",
                table: "Cities",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CityIdOld",
                table: "Cities",
                type: "integer",
                nullable: false,
                defaultValueSql: "0",
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "House",
                table: "Addresses",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                defaultValueSql: "''",
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30,
                oldDefaultValueSql: "''");

            migrationBuilder.AlterColumn<Guid>(
                name: "CountryId",
                table: "Addresses",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "CityId",
                table: "Addresses",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AddressObjectNames_AddressObjectId",
                table: "AddressObjectNames",
                column: "AddressObjectId");

            migrationBuilder.AddForeignKey(
                name: "FK_Addresses_Cities_CityId",
                table: "Addresses",
                column: "CityId",
                principalTable: "Cities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Addresses_Countries_CountryId",
                table: "Addresses",
                column: "CountryId",
                principalTable: "Countries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Addresses_Regions_RegionId",
                table: "Addresses",
                column: "RegionId",
                principalTable: "Regions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Addresses_Streets_StreetId",
                table: "Addresses",
                column: "StreetId",
                principalTable: "Streets",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Cities_Countries_CountryId",
                table: "Cities",
                column: "CountryId",
                principalTable: "Countries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Cities_Regions_RegionId",
                table: "Cities",
                column: "RegionId",
                principalTable: "Regions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Regions_Countries_CountryId",
                table: "Regions",
                column: "CountryId",
                principalTable: "Countries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Streets_AddressObjects_StreetTypeId",
                table: "Streets",
                column: "StreetTypeId",
                principalTable: "AddressObjects",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Streets_Cities_CityId",
                table: "Streets",
                column: "CityId",
                principalTable: "Cities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
