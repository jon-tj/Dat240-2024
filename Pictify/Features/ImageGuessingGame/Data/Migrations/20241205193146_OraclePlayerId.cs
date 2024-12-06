using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pictify.Features.ImageGuessingGame.Data.Migrations
{
    /// <inheritdoc />
    public partial class OraclePlayerId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PlayerOracleIndex",
                table: "Games");

            migrationBuilder.AddColumn<Guid>(
                name: "OraclePlayerId",
                table: "Games",
                type: "TEXT",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OraclePlayerId",
                table: "Games");

            migrationBuilder.AddColumn<int>(
                name: "PlayerOracleIndex",
                table: "Games",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }
    }
}
