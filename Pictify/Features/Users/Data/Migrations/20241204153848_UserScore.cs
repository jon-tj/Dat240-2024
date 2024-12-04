using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pictify.Features.Users.Data.Migrations
{
    /// <inheritdoc />
    public partial class UserScore : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "NumberGamesPlayed",
                table: "Users",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Score",
                table: "Users",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NumberGamesPlayed",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Score",
                table: "Users");
        }
    }
}
