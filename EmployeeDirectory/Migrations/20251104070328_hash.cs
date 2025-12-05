using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeDirectory.Migrations
{
    /// <inheritdoc />
    public partial class hash : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 1,
                column: "Password",
                value: "$2a$11$s2HBMU4g5CkmRVD5b.VzPOt8MdJ3fXDjj7dgH6uD2DNFizX8Yq8FG");

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 2,
                column: "Password",
                value: "$2a$11$s2HBMU4g5CkmRVD5b.VzPOt8MdJ3fXDjj7dgH6uD2DNFizX8Yq8FG");

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 3,
                column: "Password",
                value: "$2a$11$s2HBMU4g5CkmRVD5b.VzPOt8MdJ3fXDjj7dgH6uD2DNFizX8Yq8FG");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 1,
                column: "Password",
                value: "$2a$11$KIXQvT1xdW2J9tKx3yYx6e0o8yX5s0xqfX9KjxS9dTt0xGjqBfhq6");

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
    }
}
