using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalonPos_Backend.Data.Migrations
{
    /// <inheritdoc />
    public partial class ConfigureUsersAndAuthSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEO7+8rX2+0W5x9vK3qL1mN8pR4tY6wZ2cV5bN7mQ9xL0kP3jH5gF8dS2aW4eR6t==");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Users_Email",
                table: "Users");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEChangeMeBeforeProduction==");
        }
    }
}
