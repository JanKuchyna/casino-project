using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Casino.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SyncSportEventModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "EventResults",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.UpdateData(
                table: "EventResults",
                keyColumn: "Id",
                keyValue: 0,
                column: "Name",
                value: "Success");

            migrationBuilder.UpdateData(
                table: "EventResults",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Lose");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "EventResults",
                keyColumn: "Id",
                keyValue: 0,
                column: "Name",
                value: "HomeWin");

            migrationBuilder.UpdateData(
                table: "EventResults",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Draw");

            migrationBuilder.InsertData(
                table: "EventResults",
                columns: new[] { "Id", "Name" },
                values: new object[] { 2, "AwayWin" });
        }
    }
}
