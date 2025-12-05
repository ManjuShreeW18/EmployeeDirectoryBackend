using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeDirectory.Migrations
{
    /// <inheritdoc />
    public partial class bcrypt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 1,
                column: "Password",
                value: "$2a$11$X2lD/qVWEpnAcvdcy77CO.1M8ABuYeFDwbrLJm5RswIe1NJ5gFb32");

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 2,
                column: "Password",
                value: "$2a$11$kn72M54BuZIq1SxBkawkMudRx41dJGeusngWmGgmjkI9c9z8vVWh6");

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 3,
                column: "Password",
                value: "$2a$11$pzxcxjfOrYI4tbRCxwowuudP/ca1/fCFZymPOrlQsR9dvuwSOEi3.");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 1,
                column: "Password",
                value: "$2a$11$CwTycUXWue0Thq9StjUM0uJ8gVhN2sJf7bBfN9o0V6x7fZkT9lOQe");

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 2,
                column: "Password",
                value: "$2a$11$CwTycUXWue0Thq9StjUM0uJ8gVhN2sJf7bBfN9o0V6x7fZkT9lOQe");

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 3,
                column: "Password",
                value: "$2a$11$CwTycUXWue0Thq9StjUM0uJ8gVhN2sJf7bBfN9o0V6x7fZkT9lOQe");
        }
    }
}
