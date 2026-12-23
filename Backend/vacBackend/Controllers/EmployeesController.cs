using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using vacBackend.Models;

namespace vacBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly VacacionesDbContext _context;
        public EmployeesController (VacacionesDbContext context){
            _context = context;
        }

        
        [Authorize(Roles = "Manager")]
        [HttpGet("Employees")]
        public async Task<ActionResult<IEnumerable<Empleado>>> GetCurrentEmployees()
        {
            var employees = await _context.Empleados.Select(e => new { e.Id, e.Nombre, e.Email, e.RolId, e.Rol, e.FechaCreacion, e.DiasDisponiblesVacaciones }).ToListAsync();
            return Ok(employees); //200
        }

        [Authorize(Roles = "Manager")]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var employee = await _context.Empleados
                .AsNoTracking()
                .Where(e => e.Id == id)
                .Select(e => new { e.Id, e.Nombre, e.Email, e.RolId })
                .FirstOrDefaultAsync();

            return employee is null ? NotFound() : Ok(employee);
        }

        [Authorize(Roles = "Manager,Empleado")]
        [HttpGet("me")]
        public async Task<ActionResult<IEnumerable<Empleado>>> GetCurrentEmployee()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            if (email is null) return Unauthorized();

            var employee = await _context.Empleados
                .AsNoTracking()
                .Where(e => e.Email == email)
                .Select(e => new { e.Id, e.Nombre, e.Email, e.RolId, e.Rol, e.FechaCreacion,e.DiasDisponiblesVacaciones})
                .FirstOrDefaultAsync();

            return employee is null ? NotFound() : Ok(employee);
        }

        [Authorize(Roles = "Manager")]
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
