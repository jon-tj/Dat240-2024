using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pictify.Features.Users.Data.Migrations
{
    /// <inheritdoc />
    public partial class Validators : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PasswordHash",
                table: "Users",
                newName: "HashedPassword");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "HashedPassword",
                table: "Users",
                newName: "PasswordHash");
        }
    }
}
