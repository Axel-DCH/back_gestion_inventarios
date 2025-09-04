using FABESAN.Inventario.Core.Entities;
using FABESAN.Inventario.Core.Interfaces;
using FABESAN.Inventario.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FABESAN.Inventario.Infrastructure.Repositories
{
	public class TipoGradoRepository : ITipoGradoRepository
	{
		private readonly FabLabInventarioContext _context;

		public TipoGradoRepository(FabLabInventarioContext context)
		{
			_context = context;
		}

		public async Task<TipoGrado?> getById(int id)
		{
			var tipoGrado = await _context.TipoGrado.FindAsync(id);
			return (tipoGrado != null) ? tipoGrado : null;
		}
		public async Task<IEnumerable<TipoGrado>> getAll()
		{
			var tipos = await _context.TipoGrado.ToListAsync();
			return (tipos.Any()) ? tipos : Enumerable.Empty<TipoGrado>();
		}
		public async Task<bool> postTipoGrado(TipoGrado tipo)
		{
			await _context.TipoGrado.AddAsync(tipo);
			int rows = await _context.SaveChangesAsync();
			return rows > 0;
		}
		public async Task<bool> update(TipoGrado tipo)
		{
			_context.Update(tipo);
			int rows = await _context.SaveChangesAsync();
			return rows > 0;
		}
		public async Task<bool> delete(int id)
		{
			var tipo = await _context.TipoGrado.FindAsync(id);
			if (tipo != null)
			{
				_context.TipoGrado.Remove(tipo);
				int rows = await _context.SaveChangesAsync();
				return (rows > 0);
			}
			else
			{
				return false;
			}
		}
	}
}
