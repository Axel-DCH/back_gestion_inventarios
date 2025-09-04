using FABESAN.Inventario.Core.DTOs;
using FABESAN.Inventario.Core.InterfacesServices;
using Microsoft.AspNetCore.Mvc;

namespace FABESAN.Inventario.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SolicitudEntradaController :ControllerBase
    {
        private readonly ISolicitudEntradaService _service;

        public SolicitudEntradaController (ISolicitudEntradaService service)
        {
            _service = service;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> getSolicitudEntrada(int id)
        {
            var search = await _service.getById(id);
            return (search != null) ? Ok(search) : NotFound("Solicitud no encontrada");
        }

        [HttpGet]
        public async Task<IActionResult> getSolicitudEntrada()
        {
            var search = await _service.getAll();
            return Ok(search);
        }
        [HttpGet("reciente")]
        public async Task<IActionResult> getSolicEntradaReciente()
        {
            var search = await _service.GetAllFechaRec();
            return Ok(search);
        }

        [HttpPost]
        public async Task<IActionResult> insertSolicitudEntrada(SEPostDTO postDTO)
        {
            int? idGenerado = await _service.post(postDTO);

            if (idGenerado.HasValue)
            {
                // Solicitud de entrada creada exitosamente
                return Ok(new { Id = idGenerado.Value });
            }
            else
            {
                // Error al crear la solicitud de entrada
                return BadRequest("Error al crear la solicitud de entrada");
            }
        }

        [HttpPut]
        public async Task<IActionResult> updateSolicitudEntrada(SEUpdateDTO updateDTO)
        {
            bool update = await _service.update(updateDTO);
            return Ok(update);
        }

        [HttpDelete]
        public async Task<IActionResult> deleteSolicitudEntrada(int id)
        {
            var search = await _service.delete(id);
            return (search) ? Ok(search) : BadRequest("Error al eliminar la solicitud");

        }

    }
}
