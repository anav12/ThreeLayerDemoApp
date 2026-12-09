using BusinessLogicLayer;
using DataAccessLayer.Entities;
using Microsoft.AspNetCore.Mvc;

namespace ThreeLayerDemoApp.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            this.employeeService = employeeService;
        }

        // List employees
        public async Task<IActionResult> Index()
        {
            var employees = await employeeService.GetEmployeesAsync();
            return View(employees);
        }

        // Show the Add Employee form
        [HttpGet]
        public IActionResult AddEmployee()
        {
            return View();
        }

        // Save the new employee
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddEmployee(Employee employee)
        {
            if (!ModelState.IsValid)
            {
                return View(employee);
            }

            await employeeService.AddEmployeeAsync(employee);
            return RedirectToAction("Index");
        }

        // Show the Edit Employee form
        [HttpGet]
        public async Task<IActionResult> EditEmployee(int id)
        {
            var employee = await employeeService.GetEmployeeByIdAsync(id);

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        // Save employee changes
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditEmployee(int id, Employee employee)
        {
            if (id != employee.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(employee);
            }

            var existingEmployee =
                await employeeService.GetEmployeeByIdAsync(id);

            if (existingEmployee == null)
            {
                return NotFound();
            }

            existingEmployee.FirstName = employee.FirstName;
            existingEmployee.LastName = employee.LastName;
            existingEmployee.Position = employee.Position;
            existingEmployee.Salary = employee.Salary;

            await employeeService.EditEmployeeAsync(existingEmployee);

            return RedirectToAction("Index");
        }

        // Show an employee's details
        [HttpGet]
        public async Task<IActionResult> EmployeeDetails(int id)
        {
            var employee = await employeeService.GetEmployeeByIdAsync(id);

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }
    }
}
