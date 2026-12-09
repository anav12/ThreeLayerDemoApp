using DataAccessLayer.Entities;
using DataAccessLayer.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        // List all employees
        public async Task<IEnumerable<Employee>> GetEmployeesAsync()
        {
            System.Console.WriteLine("Retrieving employees");

            return await _employeeRepository.GetEmployeesAsync();
        }

        // Get one employee
        public async Task<Employee?> GetEmployeeByIdAsync(int id)
        {
            return await _employeeRepository.GetEmployeeByIdAsync(id);
        }

        // Add employee
        public async Task AddEmployeeAsync(Employee employee)
        {
            await _employeeRepository.AddEmployeeAsync(employee);
        }

        // Edit employee
        public async Task EditEmployeeAsync(Employee employee)
        {
            await _employeeRepository.EditEmployeeAsync(employee);
        }
    }
}