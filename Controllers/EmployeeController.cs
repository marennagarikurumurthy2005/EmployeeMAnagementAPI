using EmployeeManagementAPI.Services;
using Microsoft.AspNetCore.Mvc;
namespace EmployeeManagementAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class BonusCalulationController : ControllerBase
{
    private readonly EmployeeServices _services;
    public BonusCalulationController(EmployeeServices services)
    {
        _services = services;
    }
    [HttpGet("{salary}")]
    public IActionResult GetBonus(int salary)
    {
        int bonus = _services.GetBonus(salary);
        return Ok(bonus);
    }
}