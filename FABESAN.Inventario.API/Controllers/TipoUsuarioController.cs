using FABESAN.Inventario.Core.DTOs;
using FABESAN.Inventario.Core.Entities;
using FABESAN.Inventario.Core.Interfaces;
using FABESAN.Inventario.Core.InterfacesServices;
using Microsoft.AspNetCore.Mvc;

namespace FABESAN.Inventario.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class TipoUsuarioController : ControllerBase
    {
        private readonly ITipoUsuarioService _service;

        public TipoUsuarioController(ITipoUsuarioService service)
        {
            _service = service;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTipoUsuario(int id)
        {
            var search = await _service.getById(id);
            return (search != null) ? Ok(search) : NotFound("Tipo de usuario no encontrado");
        }

        [HttpGet]
        public async Task<IActionResult> GetTipoUsuarios()
        {
            var search = await _service.getAll();
            return Ok(search);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTipoUsuario(TUPostDTO tupost)
        {
            var search = await _service.post(tupost);
            return (search) ? Ok(search) : BadRequest("Error al crear el tipo de usuario");
        }

        [HttpPut]
        public async Task <IActionResult> updateTipoUsuario(TUUpdateDTO tuupdate)
        {
            bool update = await _service.update(tuupdate);
            return Ok(update);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteTipoUsuario(int id)
        {
            var result = await _service.delete(id);
            return (result) ? Ok(result) : BadRequest("Error al eliminar el tipo de usuario");
        }
    }
}
