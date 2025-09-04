using FABESAN.Inventario.Core.DTOs;
using FABESAN.Inventario.Core.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FABESAN.Inventario.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UnidadController : ControllerBase
    {
        private readonly IUnidadService _unidadService;
        public UnidadController(IUnidadService unidadService)
        {
            _unidadService = unidadService;
        }

        [HttpGet("TraerUnidad")]
        public async Task<IActionResult> GetAll()
        {
            var unidad = await _unidadService.GetAll();
            return Ok(unidad);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var unidad = await _unidadService.GetById(id);
            if (unidad == null)
            {
                return NotFound();
            }
            return Ok(unidad);
        }

        [HttpPost("insert")]
        public async Task<IActionResult> Insert(InsertUnidadDTO insertUnidadDTO)
        {
            var result = await _unidadService.Insert(insertUnidadDTO);
            if (!result)
            {
                return BadRequest();
            }
            return Ok();
        }

        [HttpPut("actualizar")]
        public async Task<IActionResult> Update(UnidadDTO unidadDTO)
        {
            var result = await _unidadService.Update(unidadDTO);
            if (!result)
            {
                return BadRequest();
            }
            return Ok();
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _unidadService.Delete(id);
            if (!result)
                return BadRequest();
            return Ok();
        }
    }
}
