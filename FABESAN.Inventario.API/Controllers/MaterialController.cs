using FABESAN.Inventario.Core.DTOs;
using FABESAN.Inventario.Core.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FABESAN.Inventario.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MaterialController : ControllerBase
    {
        private readonly IMaterialService _materialService;

        public MaterialController(IMaterialService materialService)
        {
            _materialService = materialService;
        }

        [HttpGet("Traer_Full")]
        public async Task<IActionResult> GetAllFull()
        {
            var material = await _materialService.GetAllFull();
            return Ok(material);
        }

        [HttpGet("Traer_Detalles")]
        public async Task<IActionResult> GetDetalles()
        {
            var materiales = await _materialService.GetDetallesSQL();
            return Ok(materiales);
        }


        [HttpGet("Traer")]
        public async Task<IActionResult> GetAll()
        {
            var material = await _materialService.GetAll();
            return Ok(material);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var material = await _materialService.GetById(id);
            if (material == null)
            {
                return NotFound();
            }
            return Ok(material);
        }

        [HttpPost("Insert")]
        public async Task<IActionResult> Insert(MaterialInsertDTO materialInsertDTO)
        {
            int? idGenerado = await _materialService.Insert(materialInsertDTO);
            if (idGenerado.HasValue)
            {
                return Ok(new { Id = idGenerado.Value });
            }
            else
            {
                return BadRequest("Error al crear el material");
            }
        }

        [HttpPut("Actualizar")]
        public async Task<IActionResult> Update(MaterialDTO materialDTO)
        {
            var result = await _materialService.Update(materialDTO);
            if (!result)
            {
                return BadRequest();
            }
            return Ok();
        }

        [HttpPut("Actualizar/cant")]
        public async Task<IActionResult> UpdateCant(MaterialUpdateCantDTO materialUpdateCantDTO)
        {
            var result = await _materialService.UpdateCant(materialUpdateCantDTO);
            if (!result)
            {
                return BadRequest();
            }
            return Ok();
        }

        [HttpPut("Actual/Salida")]
        public async Task<IActionResult> UpdateSalida(MaterialUpdateSalidaDTO materialUpdateSalidaDTO)
        {
            var result = await _materialService.UpdateSalida(materialUpdateSalidaDTO);
            if (!result)
            {
                return BadRequest();
            }
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _materialService.Delete(id);
            if (!result)
            {
                return BadRequest();
            }
            return Ok();
        }
    }
}
