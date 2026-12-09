using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ALB.DataModel.Migrations
{
    /// <inheritdoc />
    public partial class ClientsAndContactsWorkspace : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "HasInstalledEquipment",
                table: "Contacts",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Icq",
                table: "Contacts",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsExported",
                table: "Contacts",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Skype",
                table: "Contacts",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ApplicationGroupId",
                table: "Clients",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "MinistryId",
                table: "Clients",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ProfileId",
                table: "Clients",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ClientCompetitorCells",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LegacyId = table.Column<int>(type: "integer", nullable: true),
                    ClientId = table.Column<Guid>(type: "uuid", nullable: false),
                    Tab = table.Column<short>(type: "smallint", nullable: false),
                    Row = table.Column<short>(type: "smallint", nullable: false),
                    Column = table.Column<short>(type: "smallint", nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: true),
                    Text = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientCompetitorCells", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClientCompetitorCells_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ClientDocuments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LegacyId = table.Column<int>(type: "integer", nullable: true),
                    ClientId = table.Column<Guid>(type: "uuid", nullable: false),
                    DocumentDate = table.Column<DateOnly>(type: "date", nullable: true),
                    FileName = table.Column<string>(type: "text", nullable: false),
                    ContentType = table.Column<string>(type: "text", nullable: true),
                    Content = table.Column<byte[]>(type: "bytea", nullable: true),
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
                    table.PrimaryKey("PK_ClientDocuments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClientDocuments_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClientDocuments_Users_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClientDocuments_Users_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ClientReviews",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ClientId = table.Column<Guid>(type: "uuid", nullable: false),
                    RequestedById = table.Column<Guid>(type: "uuid", nullable: false),
                    RequestedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CompletedById = table.Column<Guid>(type: "uuid", nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Result = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientReviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClientReviews_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClientReviews_Users_CompletedById",
                        column: x => x.CompletedById,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClientReviews_Users_RequestedById",
                        column: x => x.RequestedById,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ClientSubscriptions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ClientId = table.Column<Guid>(type: "uuid", nullable: false),
                    RecipientId = table.Column<Guid>(type: "uuid", nullable: false),
                    Kind = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientSubscriptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClientSubscriptions_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClientSubscriptions_Users_RecipientId",
                        column: x => x.RecipientId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DirectoryAuditEntries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ActorId = table.Column<Guid>(type: "uuid", nullable: false),
                    EntityId = table.Column<Guid>(type: "uuid", nullable: false),
                    Table = table.Column<int>(type: "integer", nullable: false),
                    Action = table.Column<int>(type: "integer", nullable: false),
                    At = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Details = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DirectoryAuditEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DirectoryAuditEntries_Users_ActorId",
                        column: x => x.ActorId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DirectoryEvents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LegacyId = table.Column<int>(type: "integer", nullable: true),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Group = table.Column<string>(type: "text", nullable: false),
                    ResponsibleId = table.Column<Guid>(type: "uuid", nullable: true),
                    IsComplete = table.Column<bool>(type: "boolean", nullable: false),
                    CompletedOn = table.Column<DateOnly>(type: "date", nullable: true),
                    AuthorId = table.Column<Guid>(type: "uuid", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifyTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DirectoryEvents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DirectoryEvents_Users_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DirectoryEvents_Users_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DirectoryEvents_Users_ResponsibleId",
                        column: x => x.ResponsibleId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DirectoryLookups",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Kind = table.Column<int>(type: "integer", nullable: false),
                    LegacyId = table.Column<int>(type: "integer", nullable: true),
                    Code = table.Column<string>(type: "text", nullable: true),
                    Name = table.Column<string>(type: "text", nullable: false),
                    NameEnglish = table.Column<string>(type: "text", nullable: true),
                    NameUkrainian = table.Column<string>(type: "text", nullable: true),
                    Category = table.Column<string>(type: "text", nullable: true),
                    Subcategory = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DirectoryLookups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DirectoryNotifications",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ClientId = table.Column<Guid>(type: "uuid", nullable: false),
                    RecipientId = table.Column<Guid>(type: "uuid", nullable: false),
                    Kind = table.Column<int>(type: "integer", nullable: false),
                    RaisedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ClosedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DirectoryNotifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DirectoryNotifications_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DirectoryNotifications_Users_RecipientId",
                        column: x => x.RecipientId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ClientReviewAssignments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ReviewId = table.Column<Guid>(type: "uuid", nullable: false),
                    RecipientId = table.Column<Guid>(type: "uuid", nullable: false),
                    AssignedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ClosedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientReviewAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClientReviewAssignments_ClientReviews_ReviewId",
                        column: x => x.ReviewId,
                        principalTable: "ClientReviews",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClientReviewAssignments_Users_RecipientId",
                        column: x => x.RecipientId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ContactEvents",
                columns: table => new
                {
                    EventId = table.Column<Guid>(type: "uuid", nullable: false),
                    ContactId = table.Column<Guid>(type: "uuid", nullable: false),
                    IsComplete = table.Column<bool>(type: "boolean", nullable: false),
                    IsPrinted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactEvents", x => new { x.EventId, x.ContactId });
                    table.ForeignKey(
                        name: "FK_ContactEvents_Contacts_ContactId",
                        column: x => x.ContactId,
                        principalTable: "Contacts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ContactEvents_DirectoryEvents_EventId",
                        column: x => x.EventId,
                        principalTable: "DirectoryEvents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ContactEquipment",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LegacyId = table.Column<int>(type: "integer", nullable: true),
                    ContactId = table.Column<Guid>(type: "uuid", nullable: false),
                    EquipmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: true),
                    IsCompetitor = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactEquipment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContactEquipment_Contacts_ContactId",
                        column: x => x.ContactId,
                        principalTable: "Contacts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ContactEquipment_DirectoryLookups_EquipmentId",
                        column: x => x.EquipmentId,
                        principalTable: "DirectoryLookups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Clients_ApplicationGroupId",
                table: "Clients",
                column: "ApplicationGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Clients_MinistryId",
                table: "Clients",
                column: "MinistryId");

            migrationBuilder.CreateIndex(
                name: "IX_Clients_ProfileId",
                table: "Clients",
                column: "ProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientCompetitorCells_ClientId_Tab_Row_Column",
                table: "ClientCompetitorCells",
                columns: new[] { "ClientId", "Tab", "Row", "Column" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ClientDocuments_AuthorId",
                table: "ClientDocuments",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientDocuments_ClientId",
                table: "ClientDocuments",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientDocuments_LegacyId",
                table: "ClientDocuments",
                column: "LegacyId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ClientDocuments_OwnerId",
                table: "ClientDocuments",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientReviewAssignments_RecipientId",
                table: "ClientReviewAssignments",
                column: "RecipientId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientReviewAssignments_ReviewId_RecipientId",
                table: "ClientReviewAssignments",
                columns: new[] { "ReviewId", "RecipientId" },
                unique: true,
                filter: "\"ClosedAt\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ClientReviews_ClientId",
                table: "ClientReviews",
                column: "ClientId",
                unique: true,
                filter: "\"CompletedAt\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ClientReviews_CompletedById",
                table: "ClientReviews",
                column: "CompletedById");

            migrationBuilder.CreateIndex(
                name: "IX_ClientReviews_RequestedById",
                table: "ClientReviews",
                column: "RequestedById");

            migrationBuilder.CreateIndex(
                name: "IX_ClientSubscriptions_ClientId_RecipientId_Kind",
                table: "ClientSubscriptions",
                columns: new[] { "ClientId", "RecipientId", "Kind" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ClientSubscriptions_RecipientId",
                table: "ClientSubscriptions",
                column: "RecipientId");

            migrationBuilder.CreateIndex(
                name: "IX_ContactEquipment_ContactId",
                table: "ContactEquipment",
                column: "ContactId");

            migrationBuilder.CreateIndex(
                name: "IX_ContactEquipment_EquipmentId",
                table: "ContactEquipment",
                column: "EquipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ContactEquipment_LegacyId",
                table: "ContactEquipment",
                column: "LegacyId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ContactEvents_ContactId",
                table: "ContactEvents",
                column: "ContactId");

            migrationBuilder.CreateIndex(
                name: "IX_DirectoryAuditEntries_ActorId",
                table: "DirectoryAuditEntries",
                column: "ActorId");

            migrationBuilder.CreateIndex(
                name: "IX_DirectoryAuditEntries_Table_EntityId_At",
                table: "DirectoryAuditEntries",
                columns: new[] { "Table", "EntityId", "At" });

            migrationBuilder.CreateIndex(
                name: "IX_DirectoryEvents_AuthorId",
                table: "DirectoryEvents",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_DirectoryEvents_LegacyId",
                table: "DirectoryEvents",
                column: "LegacyId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DirectoryEvents_OwnerId",
                table: "DirectoryEvents",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_DirectoryEvents_ResponsibleId",
                table: "DirectoryEvents",
                column: "ResponsibleId");

            migrationBuilder.CreateIndex(
                name: "IX_DirectoryLookups_Kind_Code",
                table: "DirectoryLookups",
                columns: new[] { "Kind", "Code" });

            migrationBuilder.CreateIndex(
                name: "IX_DirectoryLookups_Kind_LegacyId",
                table: "DirectoryLookups",
                columns: new[] { "Kind", "LegacyId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DirectoryNotifications_ClientId_RecipientId_Kind",
                table: "DirectoryNotifications",
                columns: new[] { "ClientId", "RecipientId", "Kind" },
                unique: true,
                filter: "\"ClosedAt\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_DirectoryNotifications_RecipientId",
                table: "DirectoryNotifications",
                column: "RecipientId");

            migrationBuilder.AddForeignKey(
                name: "FK_Clients_DirectoryLookups_ApplicationGroupId",
                table: "Clients",
                column: "ApplicationGroupId",
                principalTable: "DirectoryLookups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Clients_DirectoryLookups_MinistryId",
                table: "Clients",
                column: "MinistryId",
                principalTable: "DirectoryLookups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Clients_DirectoryLookups_ProfileId",
                table: "Clients",
                column: "ProfileId",
                principalTable: "DirectoryLookups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Clients_DirectoryLookups_ApplicationGroupId",
                table: "Clients");

            migrationBuilder.DropForeignKey(
                name: "FK_Clients_DirectoryLookups_MinistryId",
                table: "Clients");

            migrationBuilder.DropForeignKey(
                name: "FK_Clients_DirectoryLookups_ProfileId",
                table: "Clients");

            migrationBuilder.DropTable(
                name: "ClientCompetitorCells");

            migrationBuilder.DropTable(
                name: "ClientDocuments");

            migrationBuilder.DropTable(
                name: "ClientReviewAssignments");

            migrationBuilder.DropTable(
                name: "ClientSubscriptions");

            migrationBuilder.DropTable(
                name: "ContactEquipment");

            migrationBuilder.DropTable(
                name: "ContactEvents");

            migrationBuilder.DropTable(
                name: "DirectoryAuditEntries");

            migrationBuilder.DropTable(
                name: "DirectoryNotifications");

            migrationBuilder.DropTable(
                name: "ClientReviews");

            migrationBuilder.DropTable(
                name: "DirectoryLookups");

            migrationBuilder.DropTable(
                name: "DirectoryEvents");

            migrationBuilder.DropIndex(
                name: "IX_Clients_ApplicationGroupId",
                table: "Clients");

            migrationBuilder.DropIndex(
                name: "IX_Clients_MinistryId",
                table: "Clients");

            migrationBuilder.DropIndex(
                name: "IX_Clients_ProfileId",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "HasInstalledEquipment",
                table: "Contacts");

            migrationBuilder.DropColumn(
                name: "Icq",
                table: "Contacts");

            migrationBuilder.DropColumn(
                name: "IsExported",
                table: "Contacts");

            migrationBuilder.DropColumn(
                name: "Skype",
                table: "Contacts");

            migrationBuilder.DropColumn(
                name: "ApplicationGroupId",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "MinistryId",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "ProfileId",
                table: "Clients");
        }
    }
}
