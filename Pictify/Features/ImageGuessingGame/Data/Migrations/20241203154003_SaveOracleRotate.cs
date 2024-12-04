using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pictify.Features.ImageGuessingGame.Data.Migrations
{
    /// <inheritdoc />
    public partial class SaveOracleRotate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "OracleRotate",
                table: "Games",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OracleRotate",
                table: "Games");
        }
    }
}
