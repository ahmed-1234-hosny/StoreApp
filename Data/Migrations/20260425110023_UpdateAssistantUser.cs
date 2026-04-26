using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAssistantUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$BS9hZlWV.sPpOEnIjzmALO2Qc3UbcCEcFkvc25DKgRGKwdopJKEoO");

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[] { 2, true, "$2a$11$rmUTBBUNiJ/PzROLNhC9MeKHaJnz8fXT2Apk.iqa68DLUpCIcS7Om", "Assistant", "Assistant" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$qHgHNvCnlmMJKZdbhKvfdOJixixRcenw9ZWukZBxBtHudNp55GZTK");
        }
    }
}
