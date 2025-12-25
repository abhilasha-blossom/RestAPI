using Microsoft.AspNetCore.Mvc;
using RestAPIPractice.Data;
using RestAPIPractice.Models;

namespace RestAPIPractice.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        // Dependency Injection
        public EmployeeController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        // GET: api/employee
        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            var employees = dbContext.Employees.ToList();
            return Ok(employees);
        }

        // GET: api/employee/1
        [HttpGet("{id}")]
        public IActionResult GetEmployeeById(int id)
        {
            var employee = dbContext.Employees.Find(id);

            if (employee == null)
                return NotFound("Employee not found");

            return Ok(employee);
        }

        // POST: api/employee
        [HttpPost]
        public IActionResult AddEmployee(Employee employee)
        {
            dbContext.Employees.Add(employee);
            dbContext.SaveChanges();

            return Ok(employee);
        }

        // PUT: api/employee/1
        [HttpPut("{id}")]
        public IActionResult UpdateEmployee(int id, Employee updatedEmployee)
        {
            var employee = dbContext.Employees.Find(id);

            if (employee == null)
                return NotFound("Employee not found");

            employee.Name = updatedEmployee.Name;
            employee.Salary = updatedEmployee.Salary;
            employee.Department = updatedEmployee.Department;

            dbContext.SaveChanges();
            return Ok(employee);
        }

        // DELETE: api/employee/1
        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            var employee = dbContext.Employees.Find(id);

            if (employee == null)
                return NotFound("Employee not found");

            dbContext.Employees.Remove(employee);
            dbContext.SaveChanges();

            return Ok("Employee deleted successfully");
        }
    }
}
