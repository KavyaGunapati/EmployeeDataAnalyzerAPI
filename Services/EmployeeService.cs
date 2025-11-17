using EmployeeDataAnalyzerAPI.Data;
using EmployeeDataAnalyzerAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeDataAnalyzerAPI.Services
{
    public class EmployeeService: IEmployeeService
    {
        private readonly AppDbContext _context;
        public EmployeeService(AppDbContext context) {
              _context = context;
        }

        public async Task<Employee> AddNewEmployee(Employee employee)
        {
           await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();
            return employee;
        }

        public async Task<Employee> DeleteEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return null;
             _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            return employee;
        }

        public async Task<List<Employee>> GetAllEmployees()
        {
            return await _context.Employees.ToListAsync();
        }

        public async Task<Employee> GetEmployeeById(int id)
        {
            return await _context.Employees.FindAsync(id);
        }

        public async Task<Employee> UpdateEmployee(int id, Employee updatedEmployee)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return null;
            employee.Name = updatedEmployee.Name;
            employee.Department = updatedEmployee.Department;
            employee.Skills = updatedEmployee.Skills;
            await _context.SaveChangesAsync();
            return employee;
        }
    }
}
