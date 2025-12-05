using EmployeeDirectory.Models;
using Microsoft.AspNetCore.JsonPatch;

namespace EmployeeDirectory.Services
{
    public interface IEmployeeService
    {
        Task<(int totalCount, List<EmployeeDTO> employees)> GetEmployeesAsync(int pageNumber, int pageSize);
        Task<EmployeeDTO> GetByIdAsync(int id);
        Task<List<EmployeeDTO>> SearchEmployeesAsync(
            string name = null,
            string designation = null,
            string role = null,
            string department = null,
            string nationality = null,
            string maritalStatus = null
        );
        Task<Employee> CreateEmployeeAsync(Employee emp);
        Task<bool> DeleteAsync(int id);
        Task<bool> UpdateAsync(int id, Employee emp);
        Task<bool> UpdatePartialAsync(int id, JsonPatchDocument<Employee> patch);
        Task<EmployeeDTO> GetMeAsync(string email);
        Task<Employee> UpdateStatusAsync(string email, string status);
        Task<object> GetEmployeeSummaryAsync();
        Task<List<EmployeeDTO>> GetEmployeesByDepartment(string email, string department = null);
    }
}
