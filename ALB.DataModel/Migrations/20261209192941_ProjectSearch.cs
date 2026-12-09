using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ALB.DataModel.Migrations
{
    /// <inheritdoc />
    public partial class ProjectSearch : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Существующие проекты и черновики получают пустой массив до загрузки конфигураций.
            migrationBuilder.AddColumn<string>(
                name: "EquipmentConfigurations",
                schema: "public",
                table: "Projects",
                type: "jsonb",
                nullable: false,
                defaultValue: "[]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EquipmentConfigurations",
                schema: "public",
                table: "Projects");
        }
    }
}
