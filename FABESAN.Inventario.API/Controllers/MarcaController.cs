using FABESAN.Inventario.Core.DTOs;
using FABESAN.Inventario.Core.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FABESAN.Inventario.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MarcaController : ControllerBase
    {
        private readonly IMarcaService _marcaService;

        public MarcaController(IMarcaService marcaService)
        {
            _marcaService = marcaService;
        }

        [HttpGet("Traer")]
        public async Task<IActionResult> GetAll()
        {
            var marca = await _marcaService.GetAll();
            return Ok(marca);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var marca = await _marcaService.GetById(id);
            if (marca == null)
            {
                return NotFound();
            }

            return Ok(marca);
        }

        [HttpPost("Insert")]
        public async Task<IActionResult> Insert(MarcaInsertDTO marcaInsertDTO)
        {
            var result = await _marcaService.Insert(marcaInsertDTO);
            if (!result)
                return BadRequest();
            return Ok();
        }

        [HttpPut("Actualizar")]
        public async Task<IActionResult> Update(MarcaDTO marcaDTO)
        {
            var result = await _marcaService.Update(marcaDTO);
            if (!result)
                return BadRequest();
            return Ok();
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _marcaService.Delete(id);
            if (!result)
                return BadRequest();
            return Ok();
        }
    }
}
