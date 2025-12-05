using EmployeeDirectory.Models;
using EmployeeDirectory.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class EmployeeController : ControllerBase
{
    private readonly IEmployeeService _service;
    private readonly ILogger<EmployeeController> _logger;

    public EmployeeController(IEmployeeService service, ILogger<EmployeeController> logger)
    {
        _service = service;
        _logger = logger;
    }

    // Get all employees
    [HttpGet]
    [Authorize(Roles = "Manager,HR")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetEmployees(int pageNumber = 1, int pageSize = 10)
    {
        var result = await _service.GetEmployeesAsync(pageNumber, pageSize);
        return Ok(new
        {
            result.totalCount,
            pageNumber,
            pageSize,
            result.employees
        });
    }

    // Get employee by id
    [HttpGet("{id}", Name = "GetById")]
    [Authorize(Roles = "Manager,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var emp = await _service.GetByIdAsync(id);
        if (emp == null) return NotFound();
        return Ok(emp);
    }

    // Search employees
    [HttpGet("search")]
    [Authorize(Roles = "Manager,HR,Employee")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SearchEmployees(
        string name = null, string designation = null, string role = null,
        string department = null, string nationality = null, string maritalStatus = null)
    {
        var employees = await _service.SearchEmployeesAsync(
            name, designation, role, department, nationality, maritalStatus
        );

        if (employees.Count == 0) return NotFound("No matching employees");
        return Ok(employees);
    }

    // Create employee
    [HttpPost]
    [Authorize(Roles = "HR")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateEmployee([FromBody] Employee emp)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var created = await _service.CreateEmployeeAsync(emp);
        if (created == null)
            return BadRequest("Email already exists");

        return CreatedAtRoute("GetById", new { id = created.Id }, created);

    }

    // Delete employee
    [HttpDelete("{id}")]
    [Authorize(Roles = "HR")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var ok = await _service.DeleteAsync(id);
        if (!ok) return NotFound();
        return NoContent();
    }

    // Update employee
    [HttpPut("{id}")]
    [Authorize(Roles = "HR,Manager")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] Employee emp)
    {
        if (id != emp.Id) return BadRequest("ID mismatch");

        var ok = await _service.UpdateAsync(id, emp);
        if (!ok) return NotFound();

        return NoContent();
    }

    // Partial update
    [HttpPatch("{id}")]
    [Authorize(Roles = "HR,Manager")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdatePartial(int id, [FromBody] JsonPatchDocument<Employee> patch)
    {
        if (patch == null) return BadRequest();

        var ok = await _service.UpdatePartialAsync(id, patch);
        if (!ok) return NotFound();

        return NoContent();
    }

    // Logged-in user's details
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMe()
    {
        var emp = await _service.GetMeAsync(User.Identity.Name);
        if (emp == null) return NotFound();

        return Ok(new { emp.FullName, emp.Email, emp.Role });
    }

    // Update current user's status
    [HttpPut("status")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStatus([FromBody] string newStatus)
    {
        var emp = await _service.UpdateStatusAsync(User.Identity.Name, newStatus);
        if (emp == null) return NotFound();

        return Ok(new { emp.Email, emp.Status });
    }

    // Employee summary
    [HttpGet("summary")]
    [Authorize(Roles = "HR,Manager")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetEmployeeSummary()
    {
        var summary = await _service.GetEmployeeSummaryAsync();
        return Ok(summary);
    }

    // Employees by department
    [HttpGet("by-department")]
    [Authorize(Roles = "Employee,HR")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetEmployeesByDepartment(string department = null)
    {
        var result = await _service.GetEmployeesByDepartment(User.Identity.Name, department);
        if (result == null || !result.Any()) return NotFound();

        return Ok(result);
    }
}
