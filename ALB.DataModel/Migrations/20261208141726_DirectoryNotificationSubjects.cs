using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ALB.DataModel.Migrations
{
    /// <inheritdoc />
    public partial class DirectoryNotificationSubjects : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DirectoryNotifications_ClientId_RecipientId_Kind",
                table: "DirectoryNotifications");

            migrationBuilder.AddColumn<Guid>(
                name: "SubjectId",
                table: "DirectoryNotifications",
                type: "uuid",
                nullable: true);

            // У уведомлений предыдущей версии был известен только клиент. Ссылка продолжает открывать его карточку.
            migrationBuilder.Sql("""UPDATE "DirectoryNotifications" SET "SubjectId" = "ClientId" WHERE "SubjectId" IS NULL;""");
            migrationBuilder.AlterColumn<Guid>(
                name: "SubjectId",
                table: "DirectoryNotifications",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DirectoryNotifications_ClientId_RecipientId_Kind_SubjectId",
                table: "DirectoryNotifications",
                columns: new[] { "ClientId", "RecipientId", "Kind", "SubjectId" },
                unique: true,
                filter: "\"ClosedAt\" IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DirectoryNotifications_ClientId_RecipientId_Kind_SubjectId",
                table: "DirectoryNotifications");

            migrationBuilder.DropColumn(
                name: "SubjectId",
                table: "DirectoryNotifications");

            migrationBuilder.CreateIndex(
                name: "IX_DirectoryNotifications_ClientId_RecipientId_Kind",
                table: "DirectoryNotifications",
                columns: new[] { "ClientId", "RecipientId", "Kind" },
                unique: true,
                filter: "\"ClosedAt\" IS NULL");
        }
    }
}
