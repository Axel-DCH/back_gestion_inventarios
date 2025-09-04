using FABESAN.Inventario.Core.DTOs;
using FABESAN.Inventario.Core.Entities;
using FABESAN.Inventario.Core.Interfaces;
using FABESAN.Inventario.Core.InterfacesServices;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;

namespace FABESAN.Inventario.API.Controllers
{
	[Route("api/[controller]")]
    [ApiController]
    public class SolicitudActualizacionController : ControllerBase
    {
        private readonly ISolicitudActualizacionService _SolicitudActualizacionService;
        public SolicitudActualizacionController(ISolicitudActualizacionService service)
        {
            _SolicitudActualizacionService = service;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var solicitudActualizacion = await _SolicitudActualizacionService.GetSolicitudActualizacion();
            return Ok(solicitudActualizacion);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSolicitudActualizacionById(int id)
        {
            var solicitudActualizacion = await _SolicitudActualizacionService.GetSolicitudActualizacionById(id);
            if(solicitudActualizacion == null)
                return NotFound();
            return Ok(solicitudActualizacion);
        }
        [HttpPost]
        public async Task<IActionResult> insertSolicitudEntrada(SolicitudActualizacionPostDTO solicitudActualizacion)
        {
            int? idGenerado = await _SolicitudActualizacionService.InsertSolicitudActualizacion(solicitudActualizacion);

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
        public async Task <IActionResult> Update(int id, [FromBody]SolicitudActualizacionDTO solicitudActualizacion)
        {
            if(id!=solicitudActualizacion.SolicitudActualizacionId)
                return BadRequest("No concuerda la informacion de la solicitud");
            var result = await _SolicitudActualizacionService.Update(solicitudActualizacion);
            if (!result)
                return BadRequest("Ocurrio un problema al actualizar la solicitud de actualizacion");
            return Ok(result);
        }
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var result =   await _SolicitudActualizacionService.Delete(id);
            if(!result)
                return BadRequest("Ocurrio un error al eliminar la solicitud de actualizacion");
            return Ok(result);
        }
        [HttpGet("detalleRec")]
        public async Task<IActionResult> GetDetalleActualizacion()
        {
            var result = await _SolicitudActualizacionService.getAllSqlDetalle();
            return Ok(result);
        }
    }
}
