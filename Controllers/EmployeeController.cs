// using EmployeeManagementAPI.Services;
// using Microsoft.AspNetCore.Mvc;
// namespace EmployeeManagementAPI.Controllers;

// [ApiController]
// [Route("[controller]")]
// public class BonusCalulationController : ControllerBase
// {
//     private readonly EmployeeServices _services;
//     public BonusCalulationController(EmployeeServices services)
//     {
//         _services = services;
//     }
//     [HttpGet("{salary}")]
//     public IActionResult GetBonus(int salary)
//     {
//         int bonus = _services.GetBonus(salary);
//         return Ok(bonus);
//     }
// }

using System.Globalization;
using EmployeeManagementAPI.Models;
using EmployeeManagementAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly EmployeeServices _service;
        public EmployeeController(EmployeeServices services)
        {
            _service = services;
        }

        [HttpGet]
        public IActionResult GetEmployees()
        {
            var employees = _service.GetAll();
            if (employees == null)
            {
                return NotFound("Employee Not Found");
            }
            return Ok(employees);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var employee = _service.GetById(id);
            if (employee == null)
            {
                return NotFound("Not there");
            }
            return Ok(employee);
        }

        [HttpPost]
        public IActionResult AddEmp(Employee employee)
        {
            var createdEmp = _service.AddEmp(employee);
            return CreatedAtAction(
                nameof(GetEmployees),
                new {id = createdEmp.id},
                createdEmp
            );
        }
    }
}