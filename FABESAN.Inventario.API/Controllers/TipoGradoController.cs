using FABESAN.Inventario.Core.DTOs;
using FABESAN.Inventario.Core.InterfacesServices;
using FABESAN.Inventario.Core.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FABESAN.Inventario.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class TipoGradoController : ControllerBase
	{
		private readonly ITipoGradoService _tipoGradoService;

		public TipoGradoController(ITipoGradoService tipoGradoService)
		{
			_tipoGradoService = tipoGradoService;
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> GetTipoGradoById(int id)
		{
			var tipoGrado = await _tipoGradoService.getById(id);
			return (tipoGrado != null) ? Ok(tipoGrado) : NotFound("Tipo de grado no encontrado");
		}

		[HttpGet]
		public async Task<IActionResult> GetAllTipoGrado()
		{
			var tiposGrados = await _tipoGradoService.getAll();
			return Ok(tiposGrados);
		}

		[HttpPost]
		public async Task<IActionResult> CreateTipoGrado(TipoGradoPostDTO tipoGradoPostDTO)
		{
			var result = await _tipoGradoService.post(tipoGradoPostDTO);
			return (result) ? Ok(result) : BadRequest("Error al crear el tipo de grado");
		}

		[HttpPut]
		public async Task<IActionResult> UpdateTipoGrado(TipoGradoDTO tipoGradoDTO)
		{
			bool update = await _tipoGradoService.update(tipoGradoDTO);
			return Ok(update);
		}

		[HttpDelete]
		public async Task<IActionResult> DeleteTipoGrado(int id)
		{
			var result = await _tipoGradoService.delete(id);
			return (result) ? Ok(result) : BadRequest("Error al eliminar el tipo de grado");
		}
	}
}
