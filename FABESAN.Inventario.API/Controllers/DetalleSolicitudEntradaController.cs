using FABESAN.Inventario.Core.DTOs;
using FABESAN.Inventario.Core.Entities;
using FABESAN.Inventario.Core.InterfacesServices;
using Microsoft.AspNetCore.Mvc;

namespace FABESAN.Inventario.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DetalleSolicitudEntradaController : ControllerBase
    {
        private readonly IDetalleSolicitudEntradaService _service;

        public DetalleSolicitudEntradaController(IDetalleSolicitudEntradaService service)
        {
            _service = service;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> getDetalleSolicitudEntrada(int id)
        {
            var search = await _service.getById(id);
            return (search != null) ? Ok(search) : NotFound("Detalle de solicitud no encontrada");
        }

        [HttpGet]
        public async Task<IActionResult> getDetalleSolicitudEntrada()
        {
            var search = await _service.getAll();
            return Ok(search);
        }

        [HttpPost]
        public async Task<IActionResult> insertDetalleSolicitudEntrada(DSEPostDTO postDTO)
        {
            var search = await _service.post(postDTO);
            return (search) ? Ok(search) : BadRequest("Error al crear el detalle de la solicitud");
        }

        [HttpPut]
        public async Task<IActionResult> updateDetalleSolicitudEntrada(DSEUpdateDTO updateDTO)
        {
            bool update = await _service.update(updateDTO);
            return Ok(update);
        }

        [HttpDelete]
        public async Task<IActionResult> deleteDetalleSolicitudEntrada(int id)
        {
            var search = await _service.delete(id);
            return (search) ? Ok(search) : BadRequest("Error al eliminar el detalle de solicitud");
        }

        [HttpGet("SQL/{id}")]
        public async Task<IActionResult> getComandoSQL(int id)
        {
            var detalles = await _service.GetDetalleSolicitudEntradaByIdAsync(id);
            return Ok(detalles);
        }
    }
}
