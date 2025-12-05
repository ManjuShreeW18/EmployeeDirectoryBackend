using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeeDirectory.Controllers;
using EmployeeDirectory.Data;
using EmployeeDirectory.Models;
using EmployeeDirectory.Services;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Xunit;

namespace EmployeeDirectory.Tests.controller
{
    public class EmployeeControllerTests
    {
        private readonly EmployeeDbContext _context;
        private readonly IMapper _mapper;
        private readonly IEmployeeService _service;
        private readonly EmployeeController _controller;

        public EmployeeControllerTests()
        {
            var options = new DbContextOptionsBuilder<EmployeeDbContext>()
                .UseInMemoryDatabase(System.Guid.NewGuid().ToString())
                .Options;
            _context = new EmployeeDbContext(options);

            _context.Employees.AddRange(new List<Employee>
            {
                new Employee { Id = 1, FullName = "Alpha User", Email = "alpha@test.com", Department = "IT", Status = "Active", Password = "123", Role = "Employee" },
                new Employee { Id = 2, FullName = "Beta User", Email = "beta@test.com", Department = "HR", Status = "Inactive", Password = "123", Role = "Employee" }
            });
            _context.SaveChanges();

            var config = new MapperConfiguration(cfg => cfg.CreateMap<Employee, EmployeeDTO>().ReverseMap());
            _mapper = config.CreateMapper();

            _service = new EmployeeService(_context, _mapper);

            var user = new ClaimsPrincipal(new ClaimsIdentity(
                new[] { new Claim(ClaimTypes.Name, "alpha@test.com"), new Claim(ClaimTypes.Role, "HR") },
                "MockAuth"));

            _controller = new EmployeeController(_service,
                new Microsoft.Extensions.Logging.Logger<EmployeeController>(new Microsoft.Extensions.Logging.LoggerFactory()));

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = user }
            };
        }

        // Get All Employees
        [Fact]
        public async Task GetEmployees_ReturnsOk()
        {
            // Act
            var result = await _controller.GetEmployees();

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, ok.StatusCode);
        }

        // Get Employee by Id
        [Fact]
        public async Task GetById_ReturnsOk_WhenFound()
        {
            // Arrange
            var id = 1;

            // Act
            var result = await _controller.GetById(id);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, ok.StatusCode);

            var dto = Assert.IsType<EmployeeDTO>(ok.Value);
            Assert.Equal("Alpha User", dto.FullName);
        }

        [Fact]
        public async Task GetById_ReturnsNotFound_WhenMissing()
        {
            // Arrange
            var id = 999;

            // Act
            var result = await _controller.GetById(id);

            // Assert
            var notFound = Assert.IsType<NotFoundResult>(result);
            Assert.Equal(404, notFound.StatusCode);
        }

        // Search Employees
        [Fact]
        public async Task SearchEmployees_ReturnsOk()
        {
            // Arrange
            var searchTerm = "Alpha";

            // Act
            var result = await _controller.SearchEmployees(searchTerm);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, ok.StatusCode);
        }

        [Fact]
        public async Task SearchEmployees_ReturnsNotFound_WhenNone()
        {
            // Arrange
            var searchTerm = "Unknown";

            // Act
            var result = await _controller.SearchEmployees(searchTerm);

            // Assert
            var notFound = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal(404, notFound.StatusCode);
        }

        // Create Employee
        [Fact]
        public async Task CreateEmployee_ReturnsCreated()
        {
            // Arrange
            var emp = new Employee { Id = 3, FullName = "Gamma User", Email = "gamma@test.com", Password = "1234", Role = "Employee" };

            // Act
            var result = await _controller.CreateEmployee(emp);

            // Assert
            var created = Assert.IsType<CreatedAtRouteResult>(result);
            Assert.Equal(201, created.StatusCode);

            var value = Assert.IsType<Employee>(created.Value);
            Assert.Equal("Gamma User", value.FullName);
            Assert.Equal("gamma@test.com", value.Email);
        }

        [Fact]
        public async Task CreateEmployee_ReturnsBadRequest_WhenInvalid()
        {
            // Arrange
            _controller.ModelState.AddModelError("FullName", "Required");
            var emp = new Employee { Role = "Employee" };

            // Act
            var result = await _controller.CreateEmployee(emp);

            // Assert
            var bad = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(400, bad.StatusCode);
        }

        // Delete Employee
        [Fact]
        public async Task Delete_ReturnsNoContent_WhenDeleted()
        {
            // Arrange
            var id = 1;

            // Act
            var result = await _controller.Delete(id);

            // Assert
            var noContent = Assert.IsType<NoContentResult>(result);
            Assert.Equal(204, noContent.StatusCode);
        }

        [Fact]
        public async Task Delete_ReturnsNotFound_WhenMissing()
        {
            // Arrange
            var id = 999;

            // Act
            var result = await _controller.Delete(id);

            // Assert
            var notFound = Assert.IsType<NotFoundResult>(result);
            Assert.Equal(404, notFound.StatusCode);
        }

        // Update Employee
        [Fact]
        public async Task Update_ReturnsNoContent_WhenSuccess()
        {
            // Arrange
            var existing = await _context.Employees.FindAsync(1);
            var updated = new Employee { Id = 1, FullName = "Updated User", Email = existing.Email, Password = existing.Password, Role = existing.Role };

            // Act
            var result = await _controller.Update(1, updated);

            // Assert
            var noContent = Assert.IsType<NoContentResult>(result);
            Assert.Equal(204, noContent.StatusCode);
        }

        [Fact]
        public async Task Update_ReturnsBadRequest_WhenIdMismatch()
        {
            // Arrange
            var emp = new Employee { Id = 10, Role = "Employee" };

            // Act
            var result = await _controller.Update(1, emp);

            // Assert
            var bad = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(400, bad.StatusCode);
        }

        [Fact]
        public async Task Update_ReturnsNotFound_WhenEmployeeMissing()
        {
            // Arrange
            var emp = new Employee { Id = 999, FullName = "X", Role = "Employee" };

            // Act
            var result = await _controller.Update(999, emp);

            // Assert
            var notFound = Assert.IsType<NotFoundResult>(result);
            Assert.Equal(404, notFound.StatusCode);
        }

        // Partial Update (Patch)
        [Fact]
        public async Task UpdatePartial_ReturnsNoContent_WhenPatched()
        {
            // Arrange
            var patch = new JsonPatchDocument<Employee>();
            patch.Replace(e => e.FullName, "Patched Name");

            // Act
            var result = await _controller.UpdatePartial(1, patch);

            // Assert
            var noContent = Assert.IsType<NoContentResult>(result);
            Assert.Equal(204, noContent.StatusCode);
        }

        [Fact]
        public async Task UpdatePartial_ReturnsBadRequest_WhenNull()
        {
            // Arrange
            JsonPatchDocument<Employee> patch = null;

            // Act
            var result = await _controller.UpdatePartial(1, patch);

            // Assert
            var bad = Assert.IsType<BadRequestResult>(result);
            Assert.Equal(400, bad.StatusCode);
        }

        [Fact]
        public async Task UpdatePartial_ReturnsNotFound_WhenMissing()
        {
            // Arrange
            var patch = new JsonPatchDocument<Employee>();

            // Act
            var result = await _controller.UpdatePartial(999, patch);

            // Assert
            var notFound = Assert.IsType<NotFoundResult>(result);
            Assert.Equal(404, notFound.StatusCode);
        }

        // GetMe
        [Fact]
        public async Task GetMe_ReturnsOk()
        {
            // Act
            var result = await _controller.GetMe();

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, ok.StatusCode);
        }

        [Fact]
        public async Task GetMe_ReturnsNotFound_WhenNotExists()
        {
            // Arrange
            _controller.ControllerContext.HttpContext.User =
                new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, "none@test.com") }, "MockAuth"));

            // Act
            var result = await _controller.GetMe();

            // Assert
            var notFound = Assert.IsType<NotFoundResult>(result);
            Assert.Equal(404, notFound.StatusCode);
        }

        // Update Status
        [Fact]
        public async Task UpdateStatus_ReturnsOk()
        {
            // Arrange
            var status = "On Leave";

            // Act
            var result = await _controller.UpdateStatus(status);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, ok.StatusCode);
        }

        [Fact]
        public async Task UpdateStatus_ReturnsNotFound_WhenUserNotFound()
        {
            // Arrange
            _controller.ControllerContext.HttpContext.User =
                new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, "missing@test.com") }, "MockAuth"));
            var status = "Inactive";

            // Act
            var result = await _controller.UpdateStatus(status);

            // Assert
            var notFound = Assert.IsType<NotFoundResult>(result);
            Assert.Equal(404, notFound.StatusCode);
        }

        // Employee Summary
        [Fact]
        public async Task GetEmployeeSummary_ReturnsOk()
        {
            // Act
            var result = await _controller.GetEmployeeSummary();

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, ok.StatusCode);
        }

        // Employees by Department
        [Fact]
        public async Task GetEmployeesByDepartment_ReturnsOk_WhenFound()
        {
            // Arrange
            var department = "IT";

            // Act
            var result = await _controller.GetEmployeesByDepartment(department);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, ok.StatusCode);
        }

        [Fact]
        public async Task GetEmployeesByDepartment_ReturnsNotFound_WhenNone()
        {
            // Arrange
            var department = "Finance";

            // Act
            var result = await _controller.GetEmployeesByDepartment(department);

            // Assert
            var notFound = Assert.IsType<NotFoundResult>(result);
            Assert.Equal(404, notFound.StatusCode);
        }

        // Search Employees with all filters empty
        [Fact]
        public async Task SearchEmployees_ReturnsOk_WhenAllFiltersEmpty()
        {
            // Arrange
            // No special arrangement needed

            // Act
            var result = await _controller.SearchEmployees();

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, ok.StatusCode);
        }

        // Partial Update with empty patch
        [Fact]
        public async Task UpdatePartial_ReturnsNoContent_WhenPatchEmpty()
        {
            // Arrange
            var patch = new JsonPatchDocument<Employee>();

            // Act
            var result = await _controller.UpdatePartial(1, patch);

            // Assert
            var noContent = Assert.IsType<NoContentResult>(result);
            Assert.Equal(204, noContent.StatusCode);
        }

        // Create Employee returns BadRequest when email already exists
        [Fact]
        public async Task CreateEmployee_ReturnsBadRequest_WhenEmailDuplicate()
        {
            // Arrange
            var emp = new Employee
            {
                FullName = "Duplicate User",
                Email = "alpha@test.com",
                Password = "1234",
                Role = "Employee"
            };

            // Act
            var result = await _controller.CreateEmployee(emp);

            // Assert
            var bad = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(400, bad.StatusCode);
        }



    }
}
