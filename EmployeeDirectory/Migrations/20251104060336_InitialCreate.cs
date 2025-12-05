using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EmployeeDirectory.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Designation = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    DateOfJoining = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ProfileImageUrl = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "DateOfBirth", "DateOfJoining", "Designation", "Email", "FullName", "Gender", "Location", "Password", "Phone", "ProfileImageUrl", "Role", "Status" },
                values: new object[,]
                {
                    { 1, new DateTime(1995, 6, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2021, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "App Developer", "aarav.sharma@gmail.com", "Aarav Sharma", "Male", "Hyderabad", "$2a$11$CwTycUXWue0Thq9StjUM0uJ8gVhN2sJf7bBfN9o0V6x7fZkT9lOQe", "9876543210", "/images/male.png", "Employee", 1 },
                    { 2, new DateTime(1992, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2020, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "HR Executive", "neha.verma@gmail.com", "Neha Verma", "Female", "Hyderabad", "$2a$11$CwTycUXWue0Thq9StjUM0uJ8gVhN2sJf7bBfN9o0V6x7fZkT9lOQe", "9123456780", "/images/female.png", "HR", 1 },
                    { 3, new DateTime(1988, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2019, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Project Manager", "rohan.patel@gmail.com", "Rohan Patel", "Male", "Hyderabad", "$2a$11$CwTycUXWue0Thq9StjUM0uJ8gVhN2sJf7bBfN9o0V6x7fZkT9lOQe", "9812345678", "/images/male.png", "Manager", 1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Employees");
        }
    }
}
