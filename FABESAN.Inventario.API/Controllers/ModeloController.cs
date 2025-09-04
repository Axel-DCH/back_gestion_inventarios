using FABESAN.Inventario.Core.DTOs;
using FABESAN.Inventario.Core.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FABESAN.Inventario.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ModeloController : ControllerBase
    {
        private readonly IModeloService _modeloService;

        public ModeloController(IModeloService modeloService)
        {
            _modeloService = modeloService;
        }

        [HttpGet("Traer")]
        public async Task<IActionResult> GetAll()
        {
            var modelo = await _modeloService.GetAll();
            return Ok(modelo);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var modelo = await _modeloService.GetById(id);
            if (modelo == null)
            {
                return NotFound();
            }

            return Ok(modelo);
        }

        [HttpPost("Insert")]
        public async Task<IActionResult> Insert(ModeloInsertDTO modeloInsertDTO)
        {
            var result = await _modeloService.Insert(modeloInsertDTO);
            if (!result)
                return BadRequest();
            return Ok();
        }

        [HttpPut("Actualizar")]
        public async Task<IActionResult> Update(ModeloDTO modeloDTO)
        {
            var result = await _modeloService.Update(modeloDTO);
            if (!result)
                return BadRequest();
            return Ok();
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _modeloService.Delete(id);
            if (!result)
                return BadRequest();
            return Ok();
        }

    }
}
