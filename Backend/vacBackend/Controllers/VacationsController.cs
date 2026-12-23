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
        [Authorize(Roles = "Manager, Empleado")]
        public async Task<IActionResult> Cancel(int id)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var employeeId))
                return Unauthorized();

            // Filtra por id y dueño a la vez
            var solicitud = await _context.SolicitudesVacaciones
                .FirstOrDefaultAsync(s => s.Id == id && s.EmpleadoId == employeeId);

            if (solicitud is null)
                return NotFound();

            if (solicitud.EstadoId != 1)   // 1 = Pendiente
                return Conflict("Solo se pueden eliminar solicitudes pendientes.");

            _context.SolicitudesVacaciones.Remove(solicitud);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // ========== Manager ==========

        [HttpGet("pending")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> GetPending()
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var managerId))
                return Unauthorized();

            var solicitudes = await _context.SolicitudesVacaciones
                .AsNoTracking()
                .Where(s => s.EstadoId == 1              // 1 = Pendiente
                         && s.EmpleadoId != managerId)   
                .OrderBy(s => s.FechaCreacion)           
                .Select(s => new
                {
                    s.Id,
                    s.EmpleadoId,
                    Empleado = s.Empleado.Nombre,
                    s.FechaInicio,
                    s.FechaFin,
                    s.DiasHabiles,
                    s.Motivo,
                    s.FechaCreacion
                })
                .ToListAsync();

            return Ok(solicitudes);
        }

        [HttpPut("{id:int}/approve")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Approve(int id)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var managerId))
                return Unauthorized();

            var solicitud = await _context.SolicitudesVacaciones
                .FirstOrDefaultAsync(s => s.Id == id);

            if (solicitud is null)
                return NotFound();

            if (solicitud.EmpleadoId == managerId)
                return StatusCode(StatusCodes.Status403Forbidden,
                    "Only others requests please");

            if (solicitud.EstadoId != 1)   // 1 = Pending
                return Conflict("Only pending requests please.");

            solicitud.EstadoId = 2;        // 2 = Approved
            solicitud.ManagerId = managerId;
            solicitud.FechaGestion = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPut("{id:int}/reject")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Reject(int id)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var managerId))
                return Unauthorized();

            var solicitud = await _context.SolicitudesVacaciones
                .FirstOrDefaultAsync(s => s.Id == id);

            if (solicitud is null)
                return NotFound();

            

            if (solicitud.EstadoId != 1)   // 1 = pending
                return Conflict("Only pending requests");

            solicitud.EstadoId = 3;        // 3 = Rejected
            solicitud.ManagerId = managerId;
            solicitud.FechaGestion = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return NoContent();
        }
        

    }
}
