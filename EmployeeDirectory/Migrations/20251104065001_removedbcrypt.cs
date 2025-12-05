using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeDirectory.Migrations
{
    /// <inheritdoc />
    public partial class removedbcrypt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateOfBirth", "DateOfJoining", "Password" },
                values: new object[] { new DateTime(1990, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2022, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "$2a$11$KIXQvT1xdW2J9tKx3yYx6e0o8yX5s0xqfX9KjxS9dTt0xGjqBfhq6" });

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 2,
                column: "Password",
                value: "$2a$11$KIXQvT1xdW2J9tKx3yYx6e0o8yX5s0xqfX9KjxS9dTt0xGjqBfhq6");

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 3,
                column: "Password",
                value: "$2a$11$KIXQvT1xdW2J9tKx3yYx6e0o8yX5s0xqfX9KjxS9dTt0xGjqBfhq6");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateOfBirth", "DateOfJoining", "Password" },
                values: new object[] { new DateTime(1995, 6, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2021, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "$2a$11$X2lD/qVWEpnAcvdcy77CO.1M8ABuYeFDwbrLJm5RswIe1NJ5gFb32" });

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
    }
}
