using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pictify.Features.ImageGuessingGame.Data.Migrations
{
    /// <inheritdoc />
    public partial class PlayersIntoGameDbFixId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Players_Games_GameId1",
                table: "Players");

            migrationBuilder.RenameColumn(
                name: "GameId1",
                table: "Players",
                newName: "GameId");

            migrationBuilder.RenameIndex(
                name: "IX_Players_GameId1",
                table: "Players",
                newName: "IX_Players_GameId");

            migrationBuilder.AddForeignKey(
                name: "FK_Players_Games_GameId",
                table: "Players",
                column: "GameId",
                principalTable: "Games",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Players_Games_GameId",
                table: "Players");

            migrationBuilder.RenameColumn(
                name: "GameId",
                table: "Players",
                newName: "GameId1");

            migrationBuilder.RenameIndex(
                name: "IX_Players_GameId",
                table: "Players",
                newName: "IX_Players_GameId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Players_Games_GameId1",
                table: "Players",
                column: "GameId1",
                principalTable: "Games",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
