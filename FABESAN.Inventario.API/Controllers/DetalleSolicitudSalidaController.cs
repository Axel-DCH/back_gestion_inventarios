using FABESAN.Inventario.Core.DTOs;
using FABESAN.Inventario.Core.InterfacesServices;
using FABESAN.Inventario.Core.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FABESAN.Inventario.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class DetalleSolicitudSalidaController : ControllerBase
	{
		private readonly IDetalleSolicitudSalidaService _service;

		public DetalleSolicitudSalidaController(IDetalleSolicitudSalidaService service)
		{
			_service = service;
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> GetDetalleSolicitudSalida(int id)
		{
			var d = await _service.getById(id);
			return (d != null) ? Ok(d) : NotFound("Detalle no encontrado");
		}

		[HttpGet]
		public async Task<IActionResult> GetDetalleSolicitudSalidas()
		{
			var d = await _service.getAll();
			return Ok(d);
		}

		[HttpPost]
		public async Task<IActionResult> CreateDetalleSolicitudSalida(DetalleSolicitudSalidaPostDTO d)
		{
			var result = await _service.post(d);
			return (result) ? Ok(result) : BadRequest("Error al crear detalle solicitud salida");
		}

		[HttpPut]
		public async Task<IActionResult> UpdateDetalleSolicitudSalida(DetalleSolicitudSalidaDTO d)
		{
			bool update = await _service.update(d);
			return Ok(update);
		}

		[HttpDelete]
		public async Task<IActionResult> DeleteDetalleSolicitudSalida(int id)
		{
			var result = await _service.delete(id);
			return (result) ? Ok(result) : BadRequest("Error al eliminar el detalle");
		}
        [HttpGet("SQL/{id}")]
        public async Task<IActionResult> getComandoSQL(int id)
        {
            var detalles = await _service.GetDetalleSolicitudSalidaByIdAsync(id);
            return Ok(detalles);
        }

		[HttpGet("ListMat/{id}")]
		public async Task<IActionResult> getListMatSQL(int id)
		{
			var result = await _service.GetDetallesListMat(id);
			return Ok(result);

        }
    }
}
