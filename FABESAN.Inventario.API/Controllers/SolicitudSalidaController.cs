using FABESAN.Inventario.Core.DTOs;
using FABESAN.Inventario.Core.InterfacesServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FABESAN.Inventario.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class SolicitudSalidaController : ControllerBase
	{
		private readonly ISolicitudSalidaService _service;

		public SolicitudSalidaController(ISolicitudSalidaService service)
		{
			_service = service;
		}
		[HttpGet("{id}")]
		public async Task<IActionResult> GetSolicitudSalida(int id)
		{
			var d = await _service.getById(id);
			return (d != null) ? Ok(d) : NotFound("Solicitud  no encontrado");
		}

		[HttpGet]
		public async Task<IActionResult> GetSolicitudSalidas()
		{
			var d = await _service.getAll();
			return Ok(d);
		}
		[HttpGet("detalleRec")]
		public async Task<IActionResult> GetDetalleSalida()
		{
			var result = await _service.getAllSqlDetalle();
			return Ok(result);
		}

		[HttpGet("DetallesRec/UserNorm/{id}")]
		public async Task<IActionResult> GetDetalleSalidaUserNormal(int id)
		{
			var result = await _service.getAllSqlDetalleUserNormal(id);
			return Ok(result);
        }

        [HttpGet("listDev/{id}")]
        public async Task<IActionResult> GetDevolucionItem(int id)
        {
            var result = await _service.GetDevo(id); // Añadido 'await' para esperar el resultado de la tarea asincrónica
            if (result == null)
            {
                return NotFound(); // Retorna un 404 si no se encuentra el ítem
            }
            return Ok(result); // Retorna un 200 con el resultado si se encuentra
        }


        [HttpGet("ListDevol")]
		public async Task<IActionResult> GetListDevolucion()
		{
			var result = await _service.getListDev();
			return Ok(result);

        }

		[HttpPost]
		public async Task<IActionResult> CreateSolicitudSalida(SolicitudSalidaPostDTO d)
		{
			int? result = await _service.post(d);
			if (result.HasValue)
			{

				return Ok(new { Id = result.Value });
			}
			else
			{
				return BadRequest("Error al crear la solicitud de salida");
			}
		}

		[HttpPut]
		public async Task<IActionResult> UpdateSolicitudSalida(SolicitudSalidaDTO d)
		{
			bool update = await _service.update(d);
			return Ok(update);
		}

		[HttpPut("ActualizarEstado")]
		public async Task<IActionResult> UpdateEstado(UpdateSalidaEstDTO updateSalidaEstDTO)
		{
			bool update = await _service.updateStock(updateSalidaEstDTO);
			return Ok(update);

        }

		[HttpDelete]
		public async Task<IActionResult> DeleteSolicitudSalida(int id)
		{
			var result = await _service.delete(id);
			return (result) ? Ok(result) : BadRequest("Error al eliminar la solicitud");
		}
	}
}
