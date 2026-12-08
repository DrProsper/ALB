using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ALB.DataModel.Migrations
{
    /// <inheritdoc />
    public partial class MainDb001 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Streets_StreetType_StreetTypeId",
                table: "Streets");

            migrationBuilder.DropTable(
                name: "StreetType");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "Users");

            migrationBuilder.AddForeignKey(
                name: "FK_Streets_AddressObjects_StreetTypeId",
                table: "Streets",
                column: "StreetTypeId",
                principalTable: "AddressObjects",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Streets_AddressObjects_StreetTypeId",
                table: "Streets");

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "Users",
                type: "xid",
                rowVersion: true,
                nullable: false,
                defaultValue: 0u);

            migrationBuilder.CreateTable(
                name: "StreetType",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StreetType", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StreetType_AddressObjects_Id",
                        column: x => x.Id,
                        principalTable: "AddressObjects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Streets_StreetType_StreetTypeId",
                table: "Streets",
                column: "StreetTypeId",
                principalTable: "StreetType",
                principalColumn: "Id");
        }
    }
}
