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
	public class TipoProyectoRepository : ITipoProyectoRepository
	{
		private readonly FabLabInventarioContext _context;

		public TipoProyectoRepository(FabLabInventarioContext context)
		{
			_context = context;
		}
		public async Task<TipoProyecto?> getById(int id)
		{
			var tipoProyecto = await _context.TipoProyecto.FindAsync(id);
			return (tipoProyecto != null) ? tipoProyecto : null;
		}
		public async Task<IEnumerable<TipoProyecto>> getAll()
		{
			var tipos = await _context.TipoProyecto.ToListAsync();
			return (tipos.Any()) ? tipos : Enumerable.Empty<TipoProyecto>();
		}
		public async Task<bool> postTipoProyecto(TipoProyecto tipo)
		{
			await _context.TipoProyecto.AddAsync(tipo);
			int rows = await _context.SaveChangesAsync();
			return rows > 0;
		}
		public async Task<bool> update(TipoProyecto tipo)
		{
			_context.Update(tipo);
			int rows = await _context.SaveChangesAsync();
			return rows > 0;
		}
		public async Task<bool> delete(int id)
		{
			var tipo = await _context.TipoProyecto.FindAsync(id);
			if (tipo != null)
			{
				_context.TipoProyecto.Remove(tipo);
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
