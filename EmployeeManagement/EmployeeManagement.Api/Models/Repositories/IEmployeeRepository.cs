using EmployeeManagement.Models;

namespace EmployeeManagement.Api.Models.Repositories;

public interface IEmployeeRepository
{
    Task<IEnumerable<Employee>> GetEmployees();
    Task<Employee?> GetEmployee(int employeeId);
}
