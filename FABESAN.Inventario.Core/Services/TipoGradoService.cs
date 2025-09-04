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
    public class TipoGradoService : ITipoGradoService
	{
		private readonly ITipoGradoRepository _tipoGradoRepository;

		public TipoGradoService(ITipoGradoRepository tipoGradoRepository)
		{
			_tipoGradoRepository = tipoGradoRepository;
		}
		public async Task<TipoGradoDTO?> getById(int id)
		{
			var tipo = await _tipoGradoRepository.getById(id);
			return (tipo != null) ? new TipoGradoDTO { TipoGradoId = tipo.TipoGradoId, TgDescripcion = tipo.TgDescripcion } : null;
		}
		public async Task<IEnumerable<TipoGradoDTO>> getAll()
		{
			var tipos = await _tipoGradoRepository.getAll();
			return (tipos.Any()) ? tipos.Select(t => new TipoGradoDTO { TipoGradoId = t.TipoGradoId, TgDescripcion = t.TgDescripcion }) : Enumerable.Empty<TipoGradoDTO>();
		}
		public async Task<bool> post(TipoGradoPostDTO tipoGradoDTO)
		{
			return await _tipoGradoRepository.postTipoGrado(new TipoGrado { TgDescripcion = tipoGradoDTO.TgDescripcion });
		}
		public async Task<bool> update(TipoGradoDTO tipoGradoDTO)
		{
			return await _tipoGradoRepository.update(new TipoGrado { TipoGradoId = tipoGradoDTO.TipoGradoId, TgDescripcion = tipoGradoDTO.TgDescripcion });
		}
		public async Task<bool> delete(int id)
		{
			return await _tipoGradoRepository.delete(id);
		}
	}
}
