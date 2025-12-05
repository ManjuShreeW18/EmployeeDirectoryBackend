using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeDirectory.Migrations
{
    /// <inheritdoc />
    public partial class AddressfieldAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ProfileImageUrl",
                table: "Employees",
                newName: "PermanentAddress");

            migrationBuilder.AddColumn<string>(
                name: "CurrentAddress",
                table: "Employees",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CurrentAddress", "PermanentAddress" },
                values: new object[] { "123 MG Road, Hyderabad", "45 Park Street, Hyderabad" });

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CurrentAddress", "PermanentAddress" },
                values: new object[] { "56 Jubilee Hills, Hyderabad", "12 MG Road, Hyderabad" });

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CurrentAddress", "PermanentAddress" },
                values: new object[] { "78 Banjara Hills, Hyderabad", "34 Park Avenue, Hyderabad" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CurrentAddress",
                table: "Employees");

            migrationBuilder.RenameColumn(
                name: "PermanentAddress",
                table: "Employees",
                newName: "ProfileImageUrl");

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 1,
                column: "ProfileImageUrl",
                value: "/images/male.png");

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 2,
                column: "ProfileImageUrl",
                value: "/images/female.png");

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 3,
                column: "ProfileImageUrl",
                value: "/images/male.png");
        }
    }
}
