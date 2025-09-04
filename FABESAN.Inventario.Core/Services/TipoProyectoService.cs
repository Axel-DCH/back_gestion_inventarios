using FABESAN.Inventario.Core.DTOs;
using FABESAN.Inventario.Core.Entities;
using FABESAN.Inventario.Core.Interfaces;
using FABESAN.Inventario.Core.InterfacesServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FABESAN.Inventario.Core.Services
{
    public class TipoProyectoService : ITipoProyectoService
	{
		private readonly ITipoProyectoRepository _tipoProyectoRepository;

		public TipoProyectoService(ITipoProyectoRepository tipoP)
		{
			_tipoProyectoRepository = tipoP;
		}
		public async Task<TipoProyectoDTO?> getById(int id)
		{
			var tipo = await _tipoProyectoRepository.getById(id);
			return (tipo != null) ? new TipoProyectoDTO { TipoProyectoId = tipo.TipoProyectoId, TpDescripcion = tipo.TpDescripcion } : null;
		}
		public async Task<IEnumerable<TipoProyectoDTO>> getAll()
		{
			var tipos = await _tipoProyectoRepository.getAll();
			return (tipos.Any()) ? tipos.Select(t => new TipoProyectoDTO { TipoProyectoId = t.TipoProyectoId, TpDescripcion = t.TpDescripcion }) : Enumerable.Empty<TipoProyectoDTO>();
		}
		public async Task<bool> post(TipoProyectoPostDTO tipoProyectoPostDTO)
		{
			return await _tipoProyectoRepository.postTipoProyecto(new TipoProyecto { TpDescripcion = tipoProyectoPostDTO.TpDescripcion });
		}
		public async Task<bool> update(TipoProyectoDTO tipoProyectoDTO)
		{
			return await _tipoProyectoRepository.update(new TipoProyecto { TipoProyectoId = tipoProyectoDTO.TipoProyectoId, TpDescripcion = tipoProyectoDTO.TpDescripcion });
		}
		public async Task<bool> delete(int id)
		{
			return await _tipoProyectoRepository.delete(id);
		}


	}
}