using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ALB.DataModel.Migrations
{
    /// <inheritdoc />
    public partial class NativeProjects : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "public");

            migrationBuilder.CreateTable(
                name: "Projects",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LegacyId = table.Column<int>(type: "integer", nullable: true),
                    ClientId = table.Column<Guid>(type: "uuid", nullable: true),
                    ContactId = table.Column<Guid>(type: "uuid", nullable: true),
                    ParentId = table.Column<Guid>(type: "uuid", nullable: true),
                    Title = table.Column<string>(type: "text", nullable: true),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    Prefix = table.Column<string>(type: "character(2)", nullable: true),
                    ProjectNumber = table.Column<int>(type: "integer", nullable: true),
                    ProjectDate = table.Column<DateOnly>(type: "date", nullable: true),
                    ProbableDate = table.Column<DateOnly>(type: "date", nullable: true),
                    LegacyModifyDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: true),
                    Instruments = table.Column<string>(type: "text", nullable: true),
                    LegacyClientId = table.Column<int>(type: "integer", nullable: true),
                    LegacyContactId = table.Column<int>(type: "integer", nullable: true),
                    LegacyAuthorId = table.Column<long>(type: "bigint", nullable: true),
                    LegacyOwnerId = table.Column<long>(type: "bigint", nullable: true),
                    LegacyParentId = table.Column<long>(type: "bigint", nullable: true),
                    LegacyParentProjectId = table.Column<int>(type: "integer", nullable: true),
                    LegacyCurrencyId = table.Column<int>(type: "integer", nullable: true),
                    LegacyFactId = table.Column<int>(type: "integer", nullable: true),
                    TotalDdp = table.Column<double>(type: "double precision", nullable: true),
                    TotalCip = table.Column<double>(type: "double precision", nullable: true),
                    TotalNet = table.Column<double>(type: "double precision", nullable: true),
                    ContractSum = table.Column<double>(type: "double precision", nullable: true),
                    Rate = table.Column<float>(type: "real", nullable: true),
                    Unite = table.Column<string>(type: "character(1)", nullable: true),
                    DdpCip = table.Column<bool>(type: "boolean", nullable: true),
                    Tender = table.Column<bool>(type: "boolean", nullable: true),
                    Probability = table.Column<short>(type: "smallint", nullable: true),
                    AtGroup = table.Column<string>(type: "text", nullable: true),
                    MoneySource = table.Column<short>(type: "smallint", nullable: true),
                    Segment = table.Column<string>(type: "text", nullable: true),
                    ContactStatus = table.Column<string>(type: "text", nullable: true),
                    ExportedShark = table.Column<bool>(type: "boolean", nullable: true),
                    Notes1 = table.Column<string>(type: "text", nullable: true),
                    Notes2 = table.Column<string>(type: "text", nullable: true),
                    SolutionLevel = table.Column<string>(type: "character(2)", nullable: true),
                    Budget = table.Column<bool>(type: "boolean", nullable: true),
                    MarketCode = table.Column<string>(type: "text", nullable: true),
                    CustomerType = table.Column<string>(type: "character(3)", nullable: true),
                    InShark = table.Column<bool>(type: "boolean", nullable: true),
                    SharkId = table.Column<string>(type: "text", nullable: true),
                    ProjectInitiator = table.Column<string>(type: "text", nullable: true),
                    ProjectSource = table.Column<string>(type: "text", nullable: true),
                    AppCode = table.Column<string>(type: "text", nullable: true),
                    AuthorId = table.Column<Guid>(type: "uuid", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifyTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Projects", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Projects_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Projects_Contacts_ContactId",
                        column: x => x.ContactId,
                        principalTable: "Contacts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Projects_Projects_ParentId",
                        column: x => x.ParentId,
                        principalSchema: "public",
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Projects_Users_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Projects_Users_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Projects_AuthorId",
                schema: "public",
                table: "Projects",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_ClientId",
                schema: "public",
                table: "Projects",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_ContactId",
                schema: "public",
                table: "Projects",
                column: "ContactId");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_LegacyId",
                schema: "public",
                table: "Projects",
                column: "LegacyId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Projects_OwnerId",
                schema: "public",
                table: "Projects",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_ParentId",
                schema: "public",
                table: "Projects",
                column: "ParentId");

            // Сохранённые ссылки уведомлений и аудита используют тот же GUID черновика.
            migrationBuilder.Sql("""
                LOCK TABLE public."ProjectDrafts" IN SHARE ROW EXCLUSIVE MODE;
                INSERT INTO public."Projects"
                    ("Id", "AuthorId", "OwnerId", "ClientId", "ContactId", "CreateTime", "ModifyTime", "IsDeleted", "Title", "Notes")
                SELECT "Id", "AuthorId", "OwnerId", "ClientId", "ContactId", "CreateTime", "ModifyTime", "IsDeleted", "Title", "Notes"
                FROM public."ProjectDrafts";
                """);
            migrationBuilder.DropTable(name: "ProjectDrafts", schema: "public");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DO $$ BEGIN
                    IF EXISTS (SELECT FROM public."Projects" WHERE "LegacyId" IS NOT NULL) THEN
                        RAISE EXCEPTION 'Restore the pre-import backup before reverting the projects schema';
                    END IF;
                END $$;
                """);

            migrationBuilder.CreateTable(
                name: "ProjectDrafts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AuthorId = table.Column<Guid>(type: "uuid", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                    ClientId = table.Column<Guid>(type: "uuid", nullable: false),
                    ContactId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    ModifyTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    Title = table.Column<string>(type: "text", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectDrafts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProjectDrafts_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProjectDrafts_Contacts_ContactId",
                        column: x => x.ContactId,
                        principalTable: "Contacts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProjectDrafts_Users_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProjectDrafts_Users_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProjectDrafts_AuthorId",
                table: "ProjectDrafts",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectDrafts_ClientId",
                table: "ProjectDrafts",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectDrafts_ContactId",
                table: "ProjectDrafts",
                column: "ContactId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectDrafts_OwnerId",
                table: "ProjectDrafts",
                column: "OwnerId");

            migrationBuilder.Sql("""
                INSERT INTO public."ProjectDrafts"
                    ("Id", "AuthorId", "OwnerId", "ClientId", "ContactId", "CreateTime", "ModifyTime", "IsDeleted", "Title", "Notes")
                SELECT "Id", "AuthorId", "OwnerId", "ClientId", "ContactId", "CreateTime", "ModifyTime", "IsDeleted", "Title", "Notes"
                FROM public."Projects";
                """);
            migrationBuilder.DropTable(name: "Projects", schema: "public");
        }
    }
}
