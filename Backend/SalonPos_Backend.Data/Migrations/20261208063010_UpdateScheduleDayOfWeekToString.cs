using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalonPos_Backend.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateScheduleDayOfWeekToString : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Schedules_Stylists_StylistId",
                table: "Schedules");

            migrationBuilder.AlterColumn<string>(
                name: "DayOfWeek",
                table: "Schedules",
                type: "nvarchar(25)",
                maxLength: 25,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Schedules_Stylists_StylistId",
                table: "Schedules",
                column: "StylistId",
                principalTable: "Stylists",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Schedules_Stylists_StylistId",
                table: "Schedules");

            migrationBuilder.AlterColumn<int>(
                name: "DayOfWeek",
                table: "Schedules",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(25)",
                oldMaxLength: 25);

            migrationBuilder.AddForeignKey(
                name: "FK_Schedules_Stylists_StylistId",
                table: "Schedules",
                column: "StylistId",
                principalTable: "Stylists",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
