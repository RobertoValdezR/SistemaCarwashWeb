using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaCarwashWeb.DTOs;
using SistemaCarwashWeb.Services;

namespace SistemaCarwashWeb.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ClientesController : ControllerBase
    {
        private readonly ClienteService _service;

        public ClientesController(ClienteService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Listar(
            [FromQuery] string busqueda = "")
        {
            var clientes = await _service.ListarClientes(busqueda);
            return Ok(clientes);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var cliente = await _service.ObtenerPorId(id);
            if (cliente == null)
                return NotFound(new { mensaje = "Cliente no encontrado." });
            return Ok(cliente);
        }

        [HttpGet("{id}/visitas")]
        public async Task<IActionResult> ObtenerVisitas(int id)
        {
            var visitas = await _service.ObtenerVisitasMes(id);
            return Ok(new { idCliente = id, visitasMes = visitas });
        }

        [HttpPost]
        public async Task<IActionResult> Guardar(
            [FromBody] ClienteRequestDTO dto)
        {
            var resultado = await _service.GuardarCliente(dto);
            if (!resultado)
                return BadRequest(new
                {
                    mensaje = "No se pudo guardar el cliente."
                });
            return Ok(new { mensaje = "Cliente guardado correctamente." });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Editar(int id,
            [FromBody] ClienteRequestDTO dto)
        {
            var resultado = await _service.EditarCliente(id, dto);
            if (!resultado)
                return BadRequest(new
                {
                    mensaje = "No se pudo editar el cliente."
                });
            return Ok(new { mensaje = "Cliente actualizado correctamente." });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var resultado = await _service.EliminarCliente(id);
            if (!resultado)
                return BadRequest(new
                {
                    mensaje = "No se pudo eliminar el cliente."
                });
            return Ok(new { mensaje = "Cliente eliminado correctamente." });
        }
    }
}
