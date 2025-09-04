using FABESAN.Inventario.Core.DTOs;
using FABESAN.Inventario.Core.Entities;
using FABESAN.Inventario.Core.InterfacesServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FABESAN.Inventario.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class TipoProyectoController : ControllerBase
	{
		private readonly ITipoProyectoService _tipoProyectoServices;

		public TipoProyectoController(ITipoProyectoService tipoProyectoServices)
		{
			_tipoProyectoServices = tipoProyectoServices;
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> GetTipoProyectoById(int id)
		{
			var tipoProyecto = await _tipoProyectoServices.getById(id);
			return (tipoProyecto != null )? Ok(tipoProyecto) : NotFound("Tipo de proyecto no encontrado");
		}

		[HttpGet]
		public async Task<IActionResult> GetAllTipoProyecto()
		{
			var tiposProyectos = await _tipoProyectoServices.getAll();
			return Ok(tiposProyectos);
		}

		[HttpPost]
		public async Task<IActionResult> CreateTipoProyecto(TipoProyectoPostDTO tipoProyectoPostDTO)
		{
			var result = await _tipoProyectoServices.post(tipoProyectoPostDTO);
			return (result) ? Ok(result) : BadRequest("Error al crear el tipo de proyecto");
		}

		[HttpPut]
		public async Task<IActionResult> UpdateTipoProyecto(TipoProyectoDTO tipoProyecto)
		{
			bool update = await _tipoProyectoServices.update(tipoProyecto);
			return Ok(update);
		}

		[HttpDelete]
		public async Task<IActionResult> DeleteTipoProyecto(int id)
		{
			var result = await _tipoProyectoServices.delete(id);
			return (result) ? Ok(result) : BadRequest("Error al eliminar el tipo de proyecto");
		}

	}
}
