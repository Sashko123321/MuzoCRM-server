using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MuzoCRM.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class add_telegram_id : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TelegramMessageId",
                table: "Cargos",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TelegramMessageId",
                table: "Cargos");
        }
    }
}
