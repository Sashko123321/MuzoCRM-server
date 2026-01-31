using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MuzoCRM.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class add_direct_currency : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Currency",
                table: "Cargos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DirectionForward",
                table: "Cargos",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Currency",
                table: "Cargos");

            migrationBuilder.DropColumn(
                name: "DirectionForward",
                table: "Cargos");
        }
    }
}
