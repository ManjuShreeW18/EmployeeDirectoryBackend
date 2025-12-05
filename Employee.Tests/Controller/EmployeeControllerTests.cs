using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using EmployeeDirectory.Controllers;
using EmployeeDirectory.Data;
using EmployeeDirectory.Models;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Xunit;

namespace Employee.Tests.Controller
{
    public class EmployeeControllerTests
    {
        private readonly EmployeeDbContext _context;
        private readonly Mock<IMapper> _mapperMock;
        private readonly EmployeeController _controller;

        public EmployeeControllerTests()
        {
            var options = new DbContextOptionsBuilder<EmployeeDbContext>()
                .UseInMemoryDatabase(databaseName: System.Guid.NewGuid().ToString())
                .Options;

            _context = new EmployeeDbContext(options);

            // Seed sample data
            _context.Employees.AddRange(new List<Employee>
            {
                new Employee { Id = 1, FullName = "Alpha User", Email = "alpha@test.com", Department="IT", Status="Active" },
                new Employee { Id = 2, FullName = "Beta User", Email = "beta@test.com", Department="HR", Status="Inactive" }
            });
            _context.SaveChanges();

            _mapperMock = new Mock<IMapper>();

            // Mock user (Required for [Authorize] parts)
            var user = new ClaimsPrincipal(new ClaimsIdentity(
                new[]
                {
                    new Claim(ClaimTypes.Name, "alpha@test.com"),
                    new Claim(ClaimTypes.Role, "HR")
                },
                "TestAuth"));

            _controller = new EmployeeController(
                _context,
                _mapperMock.Object,
                new Mock<Microsoft.Extensions.Logging.ILogger<EmployeeController>>().Object
            );

            // Attach HttpContext
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = user }
            };
        }

        // -------------------------------------------------------------
        // GET EMPLOYEES
        // -------------------------------------------------------------
        [Fact]
        public async Task GetEmployees_ReturnsOk()
        {
            _mapperMock.Setup(m => m.Map<List<EmployeeDTO>>(It.IsAny<List<Employee>>()))
                       .Returns(new List<EmployeeDTO>());

            var result = await _controller.GetEmployees();

            Assert.IsType<OkObjectResult>(result);
        }

        // -------------------------------------------------------------
        // GET BY ID
        // -------------------------------------------------------------
        [Fact]
        public async Task GetById_ReturnsOk_WhenExists()
        {
            var employee = await _context.Employees.FindAsync(1);

            var dto = new EmployeeDTO
            {
                Id = employee.Id,
                FullName = employee.FullName
            };

            _mapperMock.Setup(m => m.Map<EmployeeDTO>(employee)).Returns(dto);

            var result = await _controller.GetById(1);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal("Alpha User", ((EmployeeDTO)ok.Value).FullName);
        }

        [Fact]
        public async Task GetById_ReturnsNotFound_WhenMissing()
        {
            var result = await _controller.GetById(999);

            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        // -------------------------------------------------------------
        // SEARCH
        // -------------------------------------------------------------
        [Fact]
        public async Task SearchEmployees_ReturnsOk_WhenFound()
        {
            _mapperMock.Setup(m => m.Map<List<EmployeeDTO>>(It.IsAny<List<Employee>>()))
                       .Returns(new List<EmployeeDTO>());

            var result = await _controller.SearchEmployees("Alpha");

            Assert.IsType<OkObjectResult>(result.Result);
        }

        [Fact]
        public async Task SearchEmployees_ReturnsNotFound_WhenNone()
        {
            var result = await _controller.SearchEmployees("Unknown");

            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        // -------------------------------------------------------------
        // CREATE EMPLOYEE
        // -------------------------------------------------------------
        [Fact]
        public async Task CreateEmployee_ReturnsCreated()
        {
            var newEmp = new Employee
            {
                Id = 3,
                FullName = "Gamma User",
                Email = "gamma@test.com",
                Password = "12345"
            };

            var result = await _controller.CreateEmployee(newEmp);

            Assert.IsType<CreatedAtRouteResult>(result);
        }

        [Fact]
        public async Task CreateEmployee_ReturnsBadRequest_WhenModelInvalid()
        {
            _controller.ModelState.AddModelError("FullName", "Required");

            var result = await _controller.CreateEmployee(new Employee());

            Assert.IsType<BadRequestObjectResult>(result);
        }

        // -------------------------------------------------------------
        // DELETE
        // -------------------------------------------------------------
        [Fact]
        public async Task Delete_ReturnsNoContent_WhenDeleted()
        {
            var result = await _controller.Delete(1);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Delete_ReturnsNotFound_WhenMissing()
        {
            var result = await _controller.Delete(999);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        // -------------------------------------------------------------
        // UPDATE (PUT)
        // -------------------------------------------------------------
        [Fact]
        public async Task UpdateAsync_ReturnsNoContent_WhenSuccessful()
        {
            var emp = new Employee
            {
                Id = 1,
                FullName = "Updated User",
                Email = "alpha@test.com"
            };

            var original = await _context.Employees.FindAsync(1);

            _mapperMock.Setup(m => m.Map(emp, original))
                       .Callback<Employee, Employee>((src, dest) =>
                       {
                           dest.FullName = src.FullName;
                       });

            var result = await _controller.UpdateAsync(1, emp);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task UpdateAsync_ReturnsBadRequest_WhenIdMismatch()
        {
            var emp = new Employee { Id = 10, FullName = "Mismatch User" };

            var result = await _controller.UpdateAsync(1, emp);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task UpdateAsync_ReturnsNotFound_WhenMissing()
        {
            var emp = new Employee { Id = 20, FullName = "Missing" };

            var result = await _controller.UpdateAsync(20, emp);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        // -------------------------------------------------------------
        // PATCH (PARTIAL UPDATE)
        // -------------------------------------------------------------
        [Fact]
        public async Task UpdatePartial_ReturnsNoContent_WhenSuccessful()
        {
            var patch = new JsonPatchDocument<Employee>();
            patch.Replace(e => e.FullName, "Patched Name");

            var result = await _controller.UpdatePartial(2, patch);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task UpdatePartial_ReturnsBadRequest_WhenPatchNull()
        {
            var result = await _controller.UpdatePartial(1, null);

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task UpdatePartial_ReturnsNotFound_WhenMissing()
        {
            var patch = new JsonPatchDocument<Employee>();

            var result = await _controller.UpdatePartial(999, patch);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        // -------------------------------------------------------------
        // GET ME
        // -------------------------------------------------------------
        [Fact]
        public async Task GetMe_ReturnsOk()
        {
            var result = await _controller.GetMe();

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task GetMe_ReturnsNotFound_WhenUserNotInDB()
        {
            // Change the user to one that's not in DB
            var user = new ClaimsPrincipal(new ClaimsIdentity(
                new[] { new Claim(ClaimTypes.Name, "notfound@test.com") },
                "TestAuth"));

            _controller.ControllerContext.HttpContext.User = user;

            var result = await _controller.GetMe();

            Assert.IsType<NotFoundResult>(result);
        }

        // -------------------------------------------------------------
        // UPDATE STATUS
        // -------------------------------------------------------------
        [Fact]
        public async Task UpdateStatus_ReturnsOk()
        {
            var result = await _controller.UpdateStatus("On Leave");

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task UpdateStatus_ReturnsNotFound_WhenUserMissing()
        {
            var user = new ClaimsPrincipal(new ClaimsIdentity(
                new[] { new Claim(ClaimTypes.Name, "missing@test.com") },
                "TestAuth"));

            _controller.ControllerContext.HttpContext.User = user;

            var result = await _controller.UpdateStatus("Active");

            Assert.IsType<NotFoundResult>(result);
        }

        // -------------------------------------------------------------
        // GET EMPLOYEE SUMMARY
        // -------------------------------------------------------------
        [Fact]
        public async Task GetEmployeeSummary_ReturnsOk()
        {
            var result = await _controller.GetEmployeeSummary();

            Assert.IsType<OkObjectResult>(result);
        }

        // -------------------------------------------------------------
        // GET BY DEPARTMENT
        // -------------------------------------------------------------
        [Fact]
        public async Task GetEmployeesByDepartment_ReturnsOk_WhenFound()
        {
            _mapperMock.Setup(m => m.Map<List<EmployeeDTO>>(It.IsAny<List<Employee>>()))
                       .Returns(new List<EmployeeDTO>());

            var result = await _controller.GetEmployeesByDepartment("IT");

            Assert.IsType<OkObjectResult>(result.Result);
        }

        [Fact]
        public async Task GetEmployeesByDepartment_ReturnsNotFound_WhenNone()
        {
            var result = await _controller.GetEmployeesByDepartment("Sales");

            Assert.IsType<NotFoundObjectResult>(result.Result);
        }
    }
}
