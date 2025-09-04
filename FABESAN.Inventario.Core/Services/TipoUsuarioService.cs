using FABESAN.Inventario.Core.DTOs;
using FABESAN.Inventario.Core.Entities;
using FABESAN.Inventario.Core.Interfaces;
using FABESAN.Inventario.Core.InterfacesServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace FABESAN.Inventario.Core.Services
{
    public class TipoUsuarioService : ITipoUsuarioService
    {
        private readonly ITipoUsuarioRepository _tipoUsuarioRepository;

        public TipoUsuarioService(ITipoUsuarioRepository tipoUsuarioRepository)
        {
            _tipoUsuarioRepository = tipoUsuarioRepository;
        }

        public async Task<TipoUsuarioDTO?> getById(int id)
        {
            var search = await _tipoUsuarioRepository.getById(id);
            return (search != null) ? new TipoUsuarioDTO
            {
                TipoUsuarioId = search.TipoUsuarioId,
                TuDescripcion = search.TuDescripcion
            } : null;
        }

        public async Task<IEnumerable<TipoUsuarioDTO>> getAll()
        {
            var search = await _tipoUsuarioRepository.getAll();
            return (search.Any()) ? search.Select(x => new TipoUsuarioDTO
            {
                TipoUsuarioId = x.TipoUsuarioId,
                TuDescripcion = x.TuDescripcion
            }) : Enumerable.Empty<TipoUsuarioDTO>();
        }

        public async Task<bool> post(TUPostDTO tupostDTO)
        {
            return await _tipoUsuarioRepository.register(new TipoUsuario
            {
                TuDescripcion = tupostDTO.TuDescripcion,
            });
        }

        public async Task<bool> update(TUUpdateDTO tuupdateDTO)
        {
            var capture = await _tipoUsuarioRepository.getById(tuupdateDTO.TipoUsuarioId);

            capture.TuDescripcion = tuupdateDTO.TuDescripcion;

            return await _tipoUsuarioRepository.update(capture);
        }

        public async Task<bool> delete(int id)
        {
            return await _tipoUsuarioRepository.delete(id);
        }
    }
}
