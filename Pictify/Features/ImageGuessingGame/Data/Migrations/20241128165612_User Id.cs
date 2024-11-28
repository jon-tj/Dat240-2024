using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pictify.Features.ImageGuessingGame.Data.Migrations
{
    /// <inheritdoc />
    public partial class UserId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BasePlayer");

            migrationBuilder.AddColumn<string>(
                name: "PlayerIds",
                table: "Games",
                type: "TEXT",
                nullable: false,
                defaultValue: "[]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PlayerIds",
                table: "Games");

            migrationBuilder.CreateTable(
                name: "BasePlayer",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    GameId = table.Column<Guid>(type: "TEXT", nullable: true),
                    PlayerType = table.Column<string>(type: "TEXT", maxLength: 13, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BasePlayer", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BasePlayer_Games_GameId",
                        column: x => x.GameId,
                        principalTable: "Games",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BasePlayer_GameId",
                table: "BasePlayer",
                column: "GameId");
        }
    }
}
