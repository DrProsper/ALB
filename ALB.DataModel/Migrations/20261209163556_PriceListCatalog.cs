using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ALB.DataModel.Migrations
{
    /// <inheritdoc />
    public partial class PriceListCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PriceCurrencies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Abbreviation = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: false),
                    Name = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Symbol = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceCurrencies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PriceTaxCodes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Description = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Code = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    DutyPercent = table.Column<float>(type: "real", nullable: true),
                    AdditionalActions = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    IsCritical = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceTaxCodes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PriceUnits",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceUnits", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PriceSuppliers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    Address = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    Phones = table.Column<string>(type: "character varying(75)", maxLength: 75, nullable: true),
                    Faxes = table.Column<string>(type: "character varying(75)", maxLength: 75, nullable: true),
                    Email = table.Column<string>(type: "character varying(75)", maxLength: 75, nullable: true),
                    Contact = table.Column<string>(type: "character varying(75)", maxLength: 75, nullable: true),
                    ContactEmail = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    MaximumDiscount = table.Column<float>(type: "real", nullable: true),
                    SupplyTerms = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    SupplyDays = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    PaymentTerms = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    Taxes = table.Column<float>(type: "real", nullable: true),
                    PriceCoefficient = table.Column<float>(type: "real", nullable: false),
                    PriceDate = table.Column<DateOnly>(type: "date", nullable: true),
                    IsManufacturer = table.Column<bool>(type: "boolean", nullable: true),
                    LegacyCurrencyId = table.Column<int>(type: "integer", nullable: true),
                    CurrencyId = table.Column<int>(type: "integer", nullable: true),
                    Website = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    Notes = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceSuppliers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PriceSuppliers_PriceCurrencies_CurrencyId",
                        column: x => x.CurrencyId,
                        principalTable: "PriceCurrencies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PriceUnitTranslations",
                columns: table => new
                {
                    UnitId = table.Column<int>(type: "integer", nullable: false),
                    LanguageId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceUnitTranslations", x => new { x.UnitId, x.LanguageId });
                    table.ForeignKey(
                        name: "FK_PriceUnitTranslations_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Languages",
                        principalColumn: "LanguageId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PriceUnitTranslations_PriceUnits_UnitId",
                        column: x => x.UnitId,
                        principalTable: "PriceUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PriceBrokerAssignments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SupplierId = table.Column<int>(type: "integer", nullable: true),
                    LegacyUserId = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceBrokerAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PriceBrokerAssignments_PriceSuppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "PriceSuppliers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PriceBrokerAssignments_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PriceGroups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SupplierId = table.Column<int>(type: "integer", nullable: true),
                    Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    ProductLine = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    Discount = table.Column<float>(type: "real", nullable: true),
                    MinimumProfit = table.Column<float>(type: "real", nullable: true),
                    LegacyParentId = table.Column<int>(type: "integer", nullable: false),
                    ParentId = table.Column<int>(type: "integer", nullable: true),
                    Vat = table.Column<double>(type: "double precision", nullable: true),
                    IsConsumable = table.Column<bool>(type: "boolean", nullable: true),
                    IcbDiscount = table.Column<float>(type: "real", nullable: true),
                    ExtraCharge = table.Column<float>(type: "real", nullable: true),
                    IsBundleGroup = table.Column<bool>(type: "boolean", nullable: true),
                    SpecialRules = table.Column<bool>(type: "boolean", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceGroups", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PriceGroups_PriceGroups_ParentId",
                        column: x => x.ParentId,
                        principalTable: "PriceGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PriceGroups_PriceSuppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "PriceSuppliers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PriceSupplierTranslations",
                columns: table => new
                {
                    SupplierId = table.Column<int>(type: "integer", nullable: false),
                    LanguageId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    Address = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceSupplierTranslations", x => new { x.SupplierId, x.LanguageId });
                    table.ForeignKey(
                        name: "FK_PriceSupplierTranslations_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Languages",
                        principalColumn: "LanguageId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PriceSupplierTranslations_PriceSuppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "PriceSuppliers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PriceProducts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Article = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    OriginalCode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    SupplierId = table.Column<int>(type: "integer", nullable: true),
                    GroupId = table.Column<int>(type: "integer", nullable: true),
                    CurrencyId = table.Column<int>(type: "integer", nullable: true),
                    BasePrice = table.Column<double>(type: "double precision", nullable: true),
                    SpecialPrice = table.Column<double>(type: "double precision", nullable: true),
                    CipPrice = table.Column<double>(type: "double precision", nullable: true),
                    NetPrice = table.Column<double>(type: "double precision", nullable: true),
                    PriceDate = table.Column<DateOnly>(type: "date", nullable: true),
                    PreviousBasePrice = table.Column<double>(type: "double precision", nullable: true),
                    PreviousPriceDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Discount = table.Column<float>(type: "real", nullable: true),
                    IcbDiscount = table.Column<float>(type: "real", nullable: true),
                    ExtraCharge = table.Column<float>(type: "real", nullable: true),
                    MinimumProfit = table.Column<float>(type: "real", nullable: true),
                    InheritDiscount = table.Column<bool>(type: "boolean", nullable: true),
                    InheritIcbDiscount = table.Column<bool>(type: "boolean", nullable: true),
                    InheritExtraCharge = table.Column<bool>(type: "boolean", nullable: true),
                    PriceOnCall = table.Column<bool>(type: "boolean", nullable: true),
                    IsClosed = table.Column<bool>(type: "boolean", nullable: true),
                    IsImport = table.Column<bool>(type: "boolean", nullable: true),
                    IsBundle = table.Column<bool>(type: "boolean", nullable: true),
                    IsService = table.Column<bool>(type: "boolean", nullable: false),
                    ProductLine = table.Column<string>(type: "character(2)", fixedLength: true, maxLength: 2, nullable: true),
                    ShortDescription = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: true),
                    LongDescription = table.Column<string>(type: "text", nullable: true),
                    CurrentShortDescription = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: true),
                    CurrentLongDescription = table.Column<string>(type: "text", nullable: true),
                    UseCurrentDescription = table.Column<bool>(type: "boolean", nullable: true),
                    Details = table.Column<string>(type: "text", nullable: true),
                    DutyPercent = table.Column<float>(type: "real", nullable: true),
                    LegacyTaxCodeId = table.Column<int>(type: "integer", nullable: true),
                    TaxCodeId = table.Column<int>(type: "integer", nullable: true),
                    UnitId = table.Column<int>(type: "integer", nullable: true),
                    LegacyCountryId = table.Column<int>(type: "integer", nullable: false),
                    CountryId = table.Column<Guid>(type: "uuid", nullable: true),
                    NeedsCheck = table.Column<bool>(type: "boolean", nullable: true),
                    IsBlocked = table.Column<bool>(type: "boolean", nullable: true),
                    BasePriceEditorId = table.Column<int>(type: "integer", nullable: true),
                    SpecialPriceEditorId = table.Column<int>(type: "integer", nullable: true),
                    DiscountEditorId = table.Column<int>(type: "integer", nullable: true),
                    IcbDiscountEditorId = table.Column<int>(type: "integer", nullable: true),
                    ExtraChargeEditorId = table.Column<int>(type: "integer", nullable: true),
                    ClosedEditorId = table.Column<int>(type: "integer", nullable: true),
                    CurrencyEditorId = table.Column<int>(type: "integer", nullable: true),
                    DutyEditorId = table.Column<int>(type: "integer", nullable: true),
                    TaxCodeEditorId = table.Column<int>(type: "integer", nullable: true),
                    ShortDescriptionEditorId = table.Column<int>(type: "integer", nullable: true),
                    CurrentDescriptionEditorId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceProducts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PriceProducts_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PriceProducts_PriceCurrencies_CurrencyId",
                        column: x => x.CurrencyId,
                        principalTable: "PriceCurrencies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PriceProducts_PriceGroups_GroupId",
                        column: x => x.GroupId,
                        principalTable: "PriceGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PriceProducts_PriceSuppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "PriceSuppliers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PriceProducts_PriceTaxCodes_TaxCodeId",
                        column: x => x.TaxCodeId,
                        principalTable: "PriceTaxCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PriceProducts_PriceUnits_UnitId",
                        column: x => x.UnitId,
                        principalTable: "PriceUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PriceBundleComponents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BundleProductId = table.Column<int>(type: "integer", nullable: false),
                    ChildProductId = table.Column<int>(type: "integer", nullable: true),
                    LegacyChildCode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceBundleComponents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PriceBundleComponents_PriceProducts_BundleProductId",
                        column: x => x.BundleProductId,
                        principalTable: "PriceProducts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PriceBundleComponents_PriceProducts_ChildProductId",
                        column: x => x.ChildProductId,
                        principalTable: "PriceProducts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PriceProductTranslations",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "integer", nullable: false),
                    LanguageId = table.Column<int>(type: "integer", nullable: false),
                    ShortDescription = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: true),
                    LongDescription = table.Column<string>(type: "text", nullable: true),
                    ShortDescriptionEditorId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceProductTranslations", x => new { x.ProductId, x.LanguageId });
                    table.ForeignKey(
                        name: "FK_PriceProductTranslations_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Languages",
                        principalColumn: "LanguageId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PriceProductTranslations_PriceProducts_ProductId",
                        column: x => x.ProductId,
                        principalTable: "PriceProducts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PriceWeights",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProductId = table.Column<int>(type: "integer", nullable: true),
                    LegacyProductCode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Weight = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceWeights", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PriceWeights_PriceProducts_ProductId",
                        column: x => x.ProductId,
                        principalTable: "PriceProducts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PriceBrokerAssignments_SupplierId",
                table: "PriceBrokerAssignments",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_PriceBrokerAssignments_UserId",
                table: "PriceBrokerAssignments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_PriceBundleComponents_BundleProductId",
                table: "PriceBundleComponents",
                column: "BundleProductId");

            migrationBuilder.CreateIndex(
                name: "IX_PriceBundleComponents_ChildProductId",
                table: "PriceBundleComponents",
                column: "ChildProductId");

            migrationBuilder.CreateIndex(
                name: "IX_PriceGroups_ParentId",
                table: "PriceGroups",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_PriceGroups_SupplierId_Name",
                table: "PriceGroups",
                columns: new[] { "SupplierId", "Name" });

            migrationBuilder.CreateIndex(
                name: "IX_PriceProducts_Article",
                table: "PriceProducts",
                column: "Article",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PriceProducts_Code",
                table: "PriceProducts",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PriceProducts_CountryId",
                table: "PriceProducts",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_PriceProducts_CurrencyId",
                table: "PriceProducts",
                column: "CurrencyId");

            migrationBuilder.CreateIndex(
                name: "IX_PriceProducts_GroupId",
                table: "PriceProducts",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_PriceProducts_SupplierId_NeedsCheck",
                table: "PriceProducts",
                columns: new[] { "SupplierId", "NeedsCheck" });

            migrationBuilder.CreateIndex(
                name: "IX_PriceProducts_TaxCodeId",
                table: "PriceProducts",
                column: "TaxCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_PriceProducts_UnitId",
                table: "PriceProducts",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_PriceProductTranslations_LanguageId",
                table: "PriceProductTranslations",
                column: "LanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_PriceSuppliers_CurrencyId",
                table: "PriceSuppliers",
                column: "CurrencyId");

            migrationBuilder.CreateIndex(
                name: "IX_PriceSupplierTranslations_LanguageId",
                table: "PriceSupplierTranslations",
                column: "LanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_PriceTaxCodes_Code",
                table: "PriceTaxCodes",
                column: "Code");

            migrationBuilder.CreateIndex(
                name: "IX_PriceUnitTranslations_LanguageId",
                table: "PriceUnitTranslations",
                column: "LanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_PriceWeights_ProductId",
                table: "PriceWeights",
                column: "ProductId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PriceBrokerAssignments");

            migrationBuilder.DropTable(
                name: "PriceBundleComponents");

            migrationBuilder.DropTable(
                name: "PriceProductTranslations");

            migrationBuilder.DropTable(
                name: "PriceSupplierTranslations");

            migrationBuilder.DropTable(
                name: "PriceUnitTranslations");

            migrationBuilder.DropTable(
                name: "PriceWeights");

            migrationBuilder.DropTable(
                name: "PriceProducts");

            migrationBuilder.DropTable(
                name: "PriceGroups");

            migrationBuilder.DropTable(
                name: "PriceTaxCodes");

            migrationBuilder.DropTable(
                name: "PriceUnits");

            migrationBuilder.DropTable(
                name: "PriceSuppliers");

            migrationBuilder.DropTable(
                name: "PriceCurrencies");
        }
    }
}
