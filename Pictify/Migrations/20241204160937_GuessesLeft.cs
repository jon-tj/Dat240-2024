using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pictify.Migrations
{
    /// <inheritdoc />
    public partial class GuessesLeft : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GuessesLeft",
                table: "Players",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GuessesLeft",
                table: "Players");
        }
    }
}
