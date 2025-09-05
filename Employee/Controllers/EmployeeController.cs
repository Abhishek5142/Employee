using Employee.Data;
using Employee.Models;
using Employee.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Employee.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public EmployeeController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            var allEmployees = dbContext.Employees.ToList();

            return Ok(allEmployees);
        }

        [HttpGet]
        [Route("{id:guid}")]
        public IActionResult GetEmployeeById(Guid id)
        {
            var employee = dbContext.Employees.Find(id);
            if(employee is null)
            {
                return NotFound();
            }
            return Ok(employee);
        }

        [HttpPost]
        public IActionResult AddEmployee(AddEmployeeDTO addEmployeeDTO)
        {
            var employeeentity = new EmployeeModel()
            {
                Name = addEmployeeDTO.Name,
                Email = addEmployeeDTO.Email,
               phone=addEmployeeDTO.phone,
               salary=addEmployeeDTO.salary,


            };
            dbContext.Employees.Add(employeeentity);
            dbContext.SaveChanges();

            return Ok(employeeentity);
        }

        [HttpPut]
        [Route("{id:guid}")]
        public IActionResult UpdateEmployee(Guid id,UpdateEmployeeDTO updateEmployeeDTO)
        {
            var employee = dbContext.Employees.Find(id);
            if(employee is null)
            {
                return NotFound();
            }

            employee.Name = updateEmployeeDTO.Name;
            employee.Email = updateEmployeeDTO.Email;
            employee.phone = updateEmployeeDTO.phone;
            employee.salary = updateEmployeeDTO.salary;
            
            dbContext.SaveChanges();

            return Ok(employee);
        }

        [HttpDelete]
        [Route("{id:guid}")]
        public IActionResult DeleteEmployee(Guid id)
        {
            var Employee = dbContext.Employees.Find(id);
            if(Employee is null)
            {
                return NotFound();
            }
            dbContext.Employees.Remove(Employee);
            dbContext.SaveChanges();
            return Ok();
        }   
    }
}
