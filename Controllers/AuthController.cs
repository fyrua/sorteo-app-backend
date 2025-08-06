using Microsoft.AspNetCore.Mvc;
using SorteoApp.Models.Dtos;
using SorteoApp.Services.Interfaces;

namespace SorteoApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AuthController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] AdminLoginDto dto)
        {
            var token = await _adminService.AuthenticateAsync(dto);
            if (token == null)
                return Unauthorized("Usuario o contraseña incorrectos.");

            return Ok(new { Token = token });
        }

        [HttpPost("register")] // opcional si no quieres exponerlo
        public async Task<IActionResult> Register([FromBody] AdminRegisterDto dto)
        {
            var existing = await _adminService.GetByUsernameAsync(dto.Username);
            if (existing != null)
                return BadRequest("El nombre de usuario ya existe.");

            var admin = await _adminService.CreateAsync(dto);
            return Ok(new { admin.Id, admin.Username });
        }
    }
}
