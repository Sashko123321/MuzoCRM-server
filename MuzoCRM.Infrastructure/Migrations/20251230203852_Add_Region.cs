using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MuzoCRM.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Add_Region : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Regions",
                table: "Carriers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Regions",
                table: "Carriers");
        }
    }
}
