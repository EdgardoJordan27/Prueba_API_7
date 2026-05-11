using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tickets.Application.DTOs;
using Tickets.Application.UseCases;

namespace Tickets.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly AuthService _authService;

        public AccountController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterUserDto dto)
        {
            var user = await _authService.RegisterUser(dto);

            if (user == null)
                return BadRequest(new { message = "No se pudo registrar el usuario." });

            return Ok(new
            {
                message = "Usuario registrado correctamente",
                user.Id,
                user.FullName,
                user.Email,
                user.Phone
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var token = await _authService.Login(dto);

            if (token == null)
                return Unauthorized(new { message = "Email o password incorrectos." });

            return Ok(new { token });
        }

        [Authorize]
        [HttpGet("profile")]
        public IActionResult Profile()
        {
            var email = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
            var fullName = User.FindFirst("FullName")?.Value;

            return Ok(new
            {
                message = "Acceso autorizado",
                email,
                fullName
            });
        }
    }
}