using EmployeeDirectory.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace EmployeeDirectory.Data
{
    public class EmployeeDbContext : DbContext
    {
        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : base(options) { }

        public DbSet<Employee> Employees { get; set; }

        // Seed initial employees
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>().HasData(
                new Employee
                {
                    Id = 1,
                    FullName = "Aarav Sharma",
                    Email = "aarav.sharma@gmail.com",
                    Phone = "9876543210",
                    Location = "Hyderabad",
                    Designation = "App Developer",
                    Role = "Employee",
                    Password = "$2a$11$s2HBMU4g5CkmRVD5b.VzPOt8MdJ3fXDjj7dgH6uD2DNFizX8Yq8FG",
                    DateOfJoining = new DateOnly(2022, 1, 1),
                    DateOfBirth = new DateOnly(1990, 5, 20),
                    Status = "Active",
                    Gender = "Male",
                    CurrentAddress = "123 MG Road, Hyderabad",
                    Nationality = "India",
                    MaritalStatus = "Single",
                    Department = "IT"
                },
                new Employee
                {
                    Id = 2,
                    FullName = "Neha Verma",
                    Email = "neha.verma@gmail.com",
                    Phone = "9123456780",
                    Location = "Hyderabad",
                    Designation = "HR Executive",
                    Role = "HR",
                    Password = "$2a$11$s2HBMU4g5CkmRVD5b.VzPOt8MdJ3fXDjj7dgH6uD2DNFizX8Yq8FG",
                    DateOfJoining = new DateOnly(2020, 8, 1),
                    DateOfBirth = new DateOnly(1992, 11, 15),
                    Status = "Active",
                    Gender = "Female",
                    CurrentAddress = "56 Jubilee Hills, Hyderabad",
                    Nationality = "India",
                    MaritalStatus = "Married",
                    Department = "HR"
                },
                new Employee
                {
                    Id = 3,
                    FullName = "Rohan Patel",
                    Email = "rohan.patel@gmail.com",
                    Phone = "9812345678",
                    Location = "Hyderabad",
                    Designation = "Project Manager",
                    Role = "Manager",
                    Password = "$2a$11$s2HBMU4g5CkmRVD5b.VzPOt8MdJ3fXDjj7dgH6uD2DNFizX8Yq8FG",
                    DateOfJoining = new DateOnly(2019, 2, 20),
                    DateOfBirth = new DateOnly(1988, 3, 5),
                    Status = "Active",
                    Gender = "Male",
                    CurrentAddress = "78 Banjara Hills, Hyderabad",
                    Nationality = "India",
                    MaritalStatus = "Married",
                    Department = "Finance"
                }
            );

            base.OnModelCreating(modelBuilder);
        }
    }
}
