using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace vacBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            // var result = await _authService.RegisterAsync(request);
            // return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);

            return Ok(); // temporal
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            // var result = await _authService.LoginAsync(request);
            // return result.IsSuccess ? Ok(new { token = result.Value }) : Unauthorized(result.Error);

            return Ok(); // temporal
        }
        
    }

}
