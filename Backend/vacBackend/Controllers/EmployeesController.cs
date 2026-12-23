using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using vacBackend.Models;

namespace vacBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]
    public class EmployeesController : ControllerBase
    {
        private readonly VacacionesDbContext _context;
        public EmployeesController (VacacionesDbContext context){
            _context = context;
        }
         
        // private readonly IEmployeeService _employeeService;

        // public EmployeesController(IEmployeeService employeeService)
        // {
        //     _employeeService = employeeService;
        // }

        [HttpGet("me")]
        public async Task<ActionResult<IEnumerable<Empleado>>> GetCurrentEmployee()
        {
            var empID = 1;
            var empData= await _context.Empleados.FindAsync(2);
            //var employeeId = GetCurrentEmployeeId();
            // var result = await _employeeService.GetByIdAsync(employeeId);
            // return result is null ? NotFound() : Ok(result);
            
            return Ok(empData); //200
        }

        [HttpGet("statistics")]
        public async Task<IActionResult> GetCurrentStatistics()
        {
            // var employeeId = GetCurrentEmployeeId();
            // var result = await _employeeService.GetByIdAsync(employeeId);
            // return result is null ? NotFound() : Ok(result);

            return Ok();
        }


    }
}
