using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using vacBackend.Models;

namespace vacBackend.Controllers
{
    public record RegisterRequest(
    [Required, StringLength(100)] string Nombre,
    [Required, EmailAddress, StringLength(150)] string Email,
    [Required, StringLength(100, MinimumLength = 8)] string Contrasena,
    [Range(1, 2)] int RolId);

    public record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required] string Contrasena);

    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly VacacionesDbContext _context;
        private readonly IConfiguration _config;
        public AuthController(VacacionesDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            // var result = await _authService.RegisterAsync(request);
            // return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
            var email = request.Email.Trim().ToLowerInvariant();
            if (await _context.Empleados.AnyAsync(e => e.Email == email))
                return Conflict("An user with same email already exists");

            var employee = new Empleado
            {
                Nombre = request.Nombre.Trim(),
                Email = email,
                RolId = request.RolId
            };
            employee.ContrasenaHash = new PasswordHasher<Empleado>().HashPassword(employee, request.Contrasena);
            employee.DiasDisponiblesVacaciones = 12;
            employee.FechaCreacion = DateTime.UtcNow;

            _context.Empleados.Add(employee);
            await _context.SaveChangesAsync();

           
            return StatusCode(StatusCodes.Status201Created,
                new { employee.Id, employee.Nombre, employee.Email, employee.RolId });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var email = request.Email.Trim().ToLowerInvariant();
            var employee = await _context.Empleados.FirstOrDefaultAsync(e => e.Email == email);

            // Mismo mensaje en ambos casos: no revela qué emails existen
            if (employee is null)
                return Unauthorized("Credenciales inválidas.");

            var result = new PasswordHasher<Empleado>()
                .VerifyHashedPassword(employee, employee.ContrasenaHash, request.Contrasena);

            if (result == PasswordVerificationResult.Failed)
                return Unauthorized("Credenciales inválidas.");

            // Ajusta según tu tabla de roles
            var rol = employee.RolId switch
            {
                1 => "Empleado",
                2 => "Manager",
                _ => null
            };
            if (rol is null) return Forbid();

            var claims = new[]
            {
            new Claim(ClaimTypes.NameIdentifier, employee.Id.ToString()),
            new Claim(ClaimTypes.Email, employee.Email),
            new Claim(ClaimTypes.Role, rol)
        };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(600),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

            return Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token) });
        }
        
    }

}
