using AutoMapper;
using EmployeeDirectory.Data;
using EmployeeDirectory.Models;
using EmployeeDirectory.Services;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.EntityFrameworkCore;

public class EmployeeService : IEmployeeService
{
    private readonly EmployeeDbContext _db;
    private readonly IMapper _mapper;

    public EmployeeService(EmployeeDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    // Get paginated list of employees with total count
    public async Task<(int totalCount, List<EmployeeDTO> employees)> GetEmployeesAsync(int pageNumber, int pageSize)
    {
        // Get total employees count
        var totalCount = await _db.Employees.CountAsync();
        // Applying pagination
        var employees = await _db.Employees
            .OrderBy(e => e.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (totalCount, _mapper.Map<List<EmployeeDTO>>(employees));
    }

    // Get a single employee by ID
    public async Task<EmployeeDTO> GetByIdAsync(int id)
    {
        // Fetch employee if exists
        var emp = await _db.Employees.FindAsync(id);
        return _mapper.Map<EmployeeDTO>(emp);
    }

    // Search employees with optional filters
    public async Task<List<EmployeeDTO>> SearchEmployeesAsync(string name = null, string designation = null, string role = null,
        string department = null, string nationality = null, string maritalStatus = null)
    {
        var query = _db.Employees.AsQueryable();

        // Apply filters only if provided
        if (!string.IsNullOrWhiteSpace(name))
            query = query.Where(e => e.FullName.ToLower().Contains(name.ToLower()));
        if (!string.IsNullOrWhiteSpace(designation))
            query = query.Where(e => e.Designation.ToLower().Contains(designation.ToLower()));
        if (!string.IsNullOrWhiteSpace(role))
            query = query.Where(e => e.Role.ToLower().Contains(role.ToLower()));
        if (!string.IsNullOrWhiteSpace(department))
            query = query.Where(e => e.Department.ToLower().Contains(department.ToLower()));
        if (!string.IsNullOrWhiteSpace(nationality))
            query = query.Where(e => e.Nationality.ToLower().Contains(nationality.ToLower()));
        if (!string.IsNullOrWhiteSpace(maritalStatus))
            query = query.Where(e => e.MaritalStatus.ToLower().Contains(maritalStatus.ToLower()));

        var employees = await query.ToListAsync();
        return _mapper.Map<List<EmployeeDTO>>(employees);
    }

    // Create a new employee
    public async Task<Employee> CreateEmployeeAsync(Employee emp)
    {
        // check duplicate email
        var exists = await _db.Employees.AnyAsync(e => e.Email == emp.Email);
        if (exists) return null;
        // Hash password before saving
        emp.Password = BCrypt.Net.BCrypt.HashPassword(emp.Password);
        _db.Employees.Add(emp);
        await _db.SaveChangesAsync();
        return emp;
    }

    // Delete an employee by ID
    public async Task<bool> DeleteAsync(int id)
    {
        var emp = await _db.Employees.FindAsync(id);
        // Check if employee exists before deleting
        if (emp == null) return false;

        _db.Employees.Remove(emp);
        await _db.SaveChangesAsync();
        return true;
    }

    // Update an existing employee
    public async Task<bool> UpdateAsync(int id, Employee emp)
    {
        var exist = await _db.Employees.FindAsync(id);
        // Ensure employee exists
        if (exist == null) return false;

        // Hash new password if provided, else retain old password
        if (!string.IsNullOrWhiteSpace(emp.Password))
            emp.Password = BCrypt.Net.BCrypt.HashPassword(emp.Password);
        else
            emp.Password = exist.Password;

        _mapper.Map(emp, exist);
        _db.Employees.Update(exist);
        await _db.SaveChangesAsync();
        return true;
    }

    // Partial update
    public async Task<bool> UpdatePartialAsync(int id, JsonPatchDocument<Employee> patch)
    {
        var exist = await _db.Employees.FindAsync(id);
        // Ensure employee exists before applying patch
        if (exist == null) return false;

        patch.ApplyTo(exist);

        // Hash password if modified
        if (!string.IsNullOrWhiteSpace(exist.Password))
            exist.Password = BCrypt.Net.BCrypt.HashPassword(exist.Password);

        await _db.SaveChangesAsync();
        return true;
    }

    // Get employee info by email
    public async Task<EmployeeDTO> GetMeAsync(string email)
    {
        // Fetch employee if exists
        var emp = await _db.Employees.FirstOrDefaultAsync(e => e.Email == email);
        return _mapper.Map<EmployeeDTO>(emp);
    }

    // Update employee status by email
    public async Task<Employee> UpdateStatusAsync(string email, string newStatus)
    {
        var emp = await _db.Employees.FirstOrDefaultAsync(e => e.Email == email);
        // Check if employee exists
        if (emp == null) return null;

        emp.Status = newStatus;
        await _db.SaveChangesAsync();
        return emp;
    }

    // Get summary of employees by status
    public async Task<object> GetEmployeeSummaryAsync()
    {
        // Count employees by status
        var totalActive = await _db.Employees.CountAsync(e => e.Status == "Active");
        var totalInactive = await _db.Employees.CountAsync(e => e.Status == "Inactive");
        var onLeave = await _db.Employees.CountAsync(e => e.Status == "On Leave");

        // Get list of employees for each status
        var activeEmployees = await _db.Employees
            .Where(e => e.Status == "Active")
            .Select(e => new { e.FullName, e.Email, e.Department, e.Role })
            .ToListAsync();

        var inactiveEmployees = await _db.Employees
            .Where(e => e.Status == "Inactive")
            .Select(e => new { e.FullName, e.Email, e.Department, e.Role })
            .ToListAsync();

        var onLeaveEmployees = await _db.Employees
            .Where(e => e.Status == "On Leave")
            .Select(e => new { e.FullName, e.Email, e.Department, e.Role })
            .ToListAsync();

        return new
        {
            totalActive,
            totalInactive,
            onLeave,
            activeEmployees,
            inactiveEmployees,
            onLeaveEmployees
        };
    }

    // Get employees in the same department as the user or a specified department
    public async Task<List<EmployeeDTO>> GetEmployeesByDepartment(string email, string department = null)
    {
        var currentUser = await _db.Employees.FirstOrDefaultAsync(e => e.Email == email);
        // Ensure current user exists
        if (currentUser == null) return null;

        // Determine target department
        string targetDepartment = string.IsNullOrWhiteSpace(department) ? currentUser.Department : department;

        var employees = await _db.Employees
            .Where(e => e.Department.ToLower() == targetDepartment.ToLower())
            .ToListAsync();

        return _mapper.Map<List<EmployeeDTO>>(employees);
    }
}
