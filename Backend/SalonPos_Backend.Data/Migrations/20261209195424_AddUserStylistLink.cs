using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SalonPos_Backend.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddUserStylistLink : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "StylistId",
                table: "Users",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "PasswordHash", "StylistId" },
                values: new object[] { "31CDxzEb0/dM+++dMj2NYw==:ouyAMZKPlpBvDmme82k5pGOU21LR0to7bsdqhpW1DD4=", null });

            migrationBuilder.Sql("""
                IF NOT EXISTS (SELECT 1 FROM [Users] WHERE [Id] = 2 OR [Email] = N'recepcion@salonpos.hn')
                BEGIN
                    SET IDENTITY_INSERT [Users] ON;
                    INSERT INTO [Users] ([Id], [Email], [FullName], [IsActive], [PasswordHash], [RoleId], [StylistId])
                    VALUES (2, N'recepcion@salonpos.hn', N'Maria Lopez', 1, N'turh+KAY3I+TPgZFHjBtPA==:4uclDeqhmc5AxJTS8AfCP+GPUJn4YOFMNH9rNK5BG+Y=', 2, NULL);
                    SET IDENTITY_INSERT [Users] OFF;
                END

                IF NOT EXISTS (SELECT 1 FROM [Users] WHERE [Id] = 3 OR [Email] = N'estilista@salonpos.hn')
                BEGIN
                    SET IDENTITY_INSERT [Users] ON;
                    INSERT INTO [Users] ([Id], [Email], [FullName], [IsActive], [PasswordHash], [RoleId], [StylistId])
                    VALUES (3, N'estilista@salonpos.hn', N'Yesenia Orellana', 1, N'5cUbE6g8jrgG+lkwAkSTrQ==:XJPxJxY2/okbesx0J//jJrpODVB0ogBgiLfEv3Ez6dg=', 3, 1);
                    SET IDENTITY_INSERT [Users] OFF;
                END
                """);

            migrationBuilder.CreateIndex(
                name: "IX_Users_StylistId",
                table: "Users",
                column: "StylistId");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Stylists_StylistId",
                table: "Users",
                column: "StylistId",
                principalTable: "Stylists",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Stylists_StylistId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_StylistId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "StylistId",
                table: "Users");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEO7+8rX2+0W5x9vK3qL1mN8pR4tY6wZ2cV5bN7mQ9xL0kP3jH5gF8dS2aW4eR6t==");
        }
    }
}
