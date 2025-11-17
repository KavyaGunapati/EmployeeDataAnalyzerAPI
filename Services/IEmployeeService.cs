using EmployeeDataAnalyzerAPI.Models;

namespace EmployeeDataAnalyzerAPI.Services
{
    public interface IEmployeeService
    {
        Task<Employee> GetEmployeeById(int id);
        Task<List<Employee>> GetAllEmployees();
        Task<Employee> AddNewEmployee(Employee employee);
        Task<Employee> UpdateEmployee(int id,Employee updatedEmployee);
        Task<Employee> DeleteEmployee(int id);
    }
}
