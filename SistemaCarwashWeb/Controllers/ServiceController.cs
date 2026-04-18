using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaCarwashWeb.Services;

namespace SistemaCarwashWeb.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ServiciosController : ControllerBase
    {
        private readonly ClienteService _service;

        public ServiciosController(ClienteService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> ListarServicios()
        {
            var servicios = await _service.ListarServicios();
            return Ok(servicios);
        }

        [HttpGet("bebidas")]
        public async Task<IActionResult> ListarBebidas()
        {
            var bebidas = await _service.ListarBebidas();
            return Ok(bebidas);
        }
    }
}