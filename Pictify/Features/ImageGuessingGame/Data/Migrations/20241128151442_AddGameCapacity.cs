using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pictify.Features.ImageGuessingGame.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddGameCapacity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CurrentRound",
                table: "Games",
                newName: "State");

            migrationBuilder.AddColumn<int>(
                name: "CurrentRoundNumber",
                table: "Games",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MaxPlayerCount",
                table: "Games",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CurrentRoundNumber",
                table: "Games");

            migrationBuilder.DropColumn(
                name: "MaxPlayerCount",
                table: "Games");

            migrationBuilder.RenameColumn(
                name: "State",
                table: "Games",
                newName: "CurrentRound");
        }
    }
}
