using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace vacBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class VacationsController : ControllerBase
    {
        /*
        
        // private readonly IVacationRequestService _service;

        // public VacationRequestsController(IVacationRequestService service)
        // {
        //     _service = service;
        // }

        // ========== Empleado ==========

        [HttpPost]
        [Authorize(Roles = "empleado")]
        public async Task<IActionResult> Create([FromBody] CreateVacationRequest request)
        {
            // var employeeId = GetCurrentEmployeeId(); // extraer del JWT
            // var result = await _service.CreateAsync(employeeId, request);
            // return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);

            return Ok();
        }

        [HttpGet]
        [Authorize(Roles = "empleado")]
        public async Task<IActionResult> GetMyRequests([FromQuery] string? status)
        {
            // var employeeId = GetCurrentEmployeeId();
            // var result = await _service.GetByEmployeeAsync(employeeId, status);
            // return Ok(result);

            return Ok();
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
        */

    }
}
