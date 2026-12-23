using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using vacBackend.Models;

namespace vacBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class VacationsController : ControllerBase
    {
        private readonly VacacionesDbContext _context;
        public VacationsController(VacacionesDbContext context)
        {
            _context = context;
        }

        public record CreateVacationRequest(
        [Required] DateOnly? FechaInicio,
        [Required] DateOnly? FechaFin,
        [StringLength(500)] string? Motivo = null
        );




        // ========== Employee ==========

        [HttpPost]
        [Authorize(Roles = "Manager, Empleado")]
        public async Task<IActionResult> Create([FromBody] CreateVacationRequest request)
        {
            // Employee comes from token
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var employeeId))
                return Unauthorized();


            var availDays = await _context.Empleados
            .Where(e => e.Id == employeeId)   // el id viene del token
            .Select(e => (int?)e.DiasDisponiblesVacaciones)
            .FirstOrDefaultAsync();

            var begin = request.FechaInicio!.Value;
            var end = request.FechaFin!.Value;

            if (begin < DateOnly.FromDateTime(DateTime.Today))
                return BadRequest("start date can not be before today.");
            if (end < begin)
                return BadRequest("Finish date can not be before start date");

            var traslapa = await _context.SolicitudesVacaciones.AnyAsync(v =>
                v.EmpleadoId == employeeId &&
                (v.Estado.Nombre == "Pendiente" || v.Estado.Nombre == "Aprobada") &&
                v.FechaInicio <= end &&
                v.FechaFin >= begin);

            if (traslapa)
                return Conflict("You already have request for those days");

            /* Check request is not more than available days for employee */
            if (end.DayNumber - begin.DayNumber > availDays)
                return BadRequest("Too many days, limit 12 per request.");

            var cleanDays = 0;
            for (var date = begin; date <= end; date = date.AddDays(1))
            {
                if (date.DayOfWeek != DayOfWeek.Sunday)
                    cleanDays++;
            }



            var vacation = new SolicitudesVacacione
            {
                EmpleadoId = employeeId,
                FechaInicio = begin,
                FechaFin = end,
                EstadoId = 1, // this must be change since other db instance could change Index for "PENDIENTE"
                FechaCreacion = DateTime.UtcNow,
                FechaGestion = DateTime.UtcNow,
                ManagerId = 5,                               // ISSUE: fix this static manager user by dafault, should be null
                Motivo = request.Motivo is null? " " : request.Motivo,
                DiasHabiles = (short)cleanDays

            };

            _context.SolicitudesVacaciones.Add(vacation);
            await _context.SaveChangesAsync();

            return StatusCode(StatusCodes.Status201Created, new
            {
                vacation.Id,
                vacation.FechaInicio,
                vacation.FechaFin,
                vacation.Estado
            });
        }

        [HttpGet]
        [Authorize(Roles = "Manager, Empleado")]
        public async Task<IActionResult> GetMyRequests([FromQuery] string? status)
        {

            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var employeeId))
                return Unauthorized();

            var solicitudes = await _context.SolicitudesVacaciones
                .AsNoTracking()
                .Where(s => s.EmpleadoId == employeeId)
                .OrderByDescending(s => s.FechaCreacion)
                .Select(s => new
                {
                    s.Id,
                    s.FechaInicio,
                    s.FechaFin,
                    s.DiasHabiles,
                    s.Motivo,
                    s.EstadoId,
                    s.FechaCreacion,
                    s.FechaGestion
                })
                .ToListAsync();

            return Ok(solicitudes);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "empleado")]
        public async Task<IActionResult> Cancel(int id)
        {
            // var employeeId = GetCurrentEmployeeId();
            // var result = await _service.CancelAsync(employeeId, id);
            // if (result.IsSuccess) return NoContent();
            // return result.Error.Contains("no encontrada") ? NotFound() : BadRequest(result.Error);

            return NoContent();
        }

        // ========== Manager ==========

        [HttpGet("pending")]
        [Authorize(Roles = "manager")]
        public async Task<IActionResult> GetPending()
        {
            // var result = await _service.GetPendingAsync();
            // return Ok(result);

            return Ok();
        }

        [HttpPut("{id:int}/approve")]
        [Authorize(Roles = "manager")]
        public async Task<IActionResult> Approve(int id)
        {
            // var managerId = GetCurrentEmployeeId();
            // var result = await _service.ApproveAsync(managerId, id);
            // return result.IsSuccess ? Ok() : BadRequest(result.Error);

            return Ok();
        }

        [HttpPut("{id:int}/reject")]
        [Authorize(Roles = "manager")]
        public async Task<IActionResult> Reject(int id)
        {
            // var managerId = GetCurrentEmployeeId();
            // var result = await _service.RejectAsync(managerId, id);
            // return result.IsSuccess ? Ok() : BadRequest(result.Error);

            return Ok();
        }
        

    }
}
