using FABESAN.Inventario.Core.DTOs;
using FABESAN.Inventario.Core.InterfacesServices;
using Microsoft.AspNetCore.Mvc;

namespace FABESAN.Inventario.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DetalleSolicitudActualizacionController : ControllerBase
    {
        private readonly IDetalleSolicitudActualizacionService _service;

        public DetalleSolicitudActualizacionController(IDetalleSolicitudActualizacionService service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<IActionResult> GetDetalleSolicitudActualizacions()
        {
            var d = await _service.GetDetalleSolicitudActualizacion();
            return Ok(d);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDetalleSolicitudActualizacion(int id)
        {
            var d = await _service.GetDetalleSolicitudActualizacionById(id);
            return (d != null) ? Ok(d) : NotFound("Detalle no encontrado");
        }

        [HttpPost]
        public async Task<IActionResult> CreateDetalleSolicitudActualizacion(DetalleSolicitudActualizacionPostDTO d)
        {
            var result = await _service.InsertDetalleSolicitudActualizacion(d);
            return (result) ? Ok(result) : BadRequest("Error al crear detalle solicitud salida");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateDetalleSolicitudActualizacion(DetalleSolicitudActualizacionDTO d)
        {
            bool update = await _service.Update(d);
            return Ok(update);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteDetalleSolicitudActualizacion(int id)
        {
            var result = await _service.Delete(id);
            return (result) ? Ok(result) : BadRequest("Error al eliminar el detalle");
        }

        [HttpGet("SQL/{id}")]
        public async Task<IActionResult> getComandoSQL(int id)
        {
            var detalles = await _service.GetDetalleSolicitudActualizacionByIdAsync(id);
            return Ok(detalles);
        }
    }
}
