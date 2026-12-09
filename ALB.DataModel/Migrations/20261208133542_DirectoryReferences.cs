using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ALB.DataModel.Migrations
{
    /// <inheritdoc />
    public partial class DirectoryReferences : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsRetired",
                table: "DirectoryLookups",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasCompetitorEquipment",
                table: "Clients",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "CompetitorMatrixCaptions",
                columns: table => new
                {
                    Axis = table.Column<int>(type: "integer", nullable: false),
                    Position = table.Column<int>(type: "integer", nullable: false),
                    Caption = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompetitorMatrixCaptions", x => new { x.Axis, x.Position });
                });

            migrationBuilder.CreateTable(
                name: "DirectoryBusinessReferences",
                columns: table => new
                {
                    Kind = table.Column<int>(type: "integer", nullable: false),
                    LegacyId = table.Column<int>(type: "integer", nullable: false),
                    ClientId = table.Column<Guid>(type: "uuid", nullable: true),
                    ContactId = table.Column<Guid>(type: "uuid", nullable: true),
                    OwnerId = table.Column<Guid>(type: "uuid", nullable: true),
                    Date = table.Column<DateOnly>(type: "date", nullable: true),
                    Number = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    IsWarning = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DirectoryBusinessReferences", x => new { x.Kind, x.LegacyId });
                    table.ForeignKey(
                        name: "FK_DirectoryBusinessReferences_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DirectoryBusinessReferences_Contacts_ContactId",
                        column: x => x.ContactId,
                        principalTable: "Contacts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DirectoryBusinessReferences_Users_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProjectDrafts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ClientId = table.Column<Guid>(type: "uuid", nullable: false),
                    ContactId = table.Column<Guid>(type: "uuid", nullable: true),
                    Title = table.Column<string>(type: "text", nullable: false),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    AuthorId = table.Column<Guid>(type: "uuid", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifyTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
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
                name: "IX_DirectoryBusinessReferences_ClientId",
                table: "DirectoryBusinessReferences",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_DirectoryBusinessReferences_ContactId",
                table: "DirectoryBusinessReferences",
                column: "ContactId");

            migrationBuilder.CreateIndex(
                name: "IX_DirectoryBusinessReferences_OwnerId",
                table: "DirectoryBusinessReferences",
                column: "OwnerId");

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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CompetitorMatrixCaptions");

            migrationBuilder.DropTable(
                name: "DirectoryBusinessReferences");

            migrationBuilder.DropTable(
                name: "ProjectDrafts");

            migrationBuilder.DropColumn(
                name: "IsRetired",
                table: "DirectoryLookups");

            migrationBuilder.DropColumn(
                name: "HasCompetitorEquipment",
                table: "Clients");
        }
    }
}
