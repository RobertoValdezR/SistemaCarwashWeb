using Microsoft.AspNetCore.Mvc;
using SistemaCarwashWeb.DTOs;
using SistemaCarwashWeb.Services;

namespace SistemaCarwashWeb.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDTO request)
        {
            if (string.IsNullOrEmpty(request.NombreUser) ||
                string.IsNullOrEmpty(request.Clave))
                return BadRequest(new { mensaje = "Complete todos los campos." });

            var resultado = await _authService.Login(request);

            if (resultado == null)
                return Unauthorized(new { mensaje = "Usuario o contraseña incorrectos." });

            return Ok(resultado);
        }
    }
}
