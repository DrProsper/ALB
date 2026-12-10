using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ALB.DataModel.Migrations
{
    /// <inheritdoc />
    public partial class PriceSupplierDirectory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "PriceSuppliers",
                type: "xid",
                rowVersion: true,
                nullable: false,
                defaultValue: 0u);

            migrationBuilder.AddColumn<int>(
                name: "SupplierId",
                table: "PriceChanges",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PriceChanges_SupplierId",
                table: "PriceChanges",
                column: "SupplierId");

            migrationBuilder.AddForeignKey(
                name: "FK_PriceChanges_PriceSuppliers_SupplierId",
                table: "PriceChanges",
                column: "SupplierId",
                principalTable: "PriceSuppliers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PriceChanges_PriceSuppliers_SupplierId",
                table: "PriceChanges");

            migrationBuilder.DropIndex(
                name: "IX_PriceChanges_SupplierId",
                table: "PriceChanges");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "PriceSuppliers");

            migrationBuilder.DropColumn(
                name: "SupplierId",
                table: "PriceChanges");
        }
    }
}
