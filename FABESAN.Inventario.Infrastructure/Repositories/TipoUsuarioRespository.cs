using FABESAN.Inventario.Core.DTOs;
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
    public class TipoUsuarioRepository : ITipoUsuarioRepository
    {
        private readonly FabLabInventarioContext _context;

        public TipoUsuarioRepository(FabLabInventarioContext context)
        {
            _context = context;
        }

        public async Task<TipoUsuario?> getById(int id)
        {
            var search = await _context.TipoUsuario.FindAsync(id);
            return (search != null) ? search : null;
        }

        public async Task<IEnumerable<TipoUsuario>> getAll()
        {
            var search = await _context.TipoUsuario.ToListAsync();
            return (search.Any()) ? search : Enumerable.Empty<TipoUsuario>();
        }

        public async Task<bool> register(TipoUsuario tu)
        {
            await _context.TipoUsuario.AddAsync(tu);
            int rows = await _context.SaveChangesAsync();
            return rows > 0;
        }

        public async Task<bool> update(TipoUsuario tu)
        {
            _context.Update(tu);
            int rows = await _context.SaveChangesAsync();
            return rows > 0;
        }

        public async Task<bool> delete(int id)
        {
            var search = await _context.TipoUsuario.FindAsync(id);
            if (search != null)
            {
                _context.TipoUsuario.Remove(search);
                int rows = await _context.SaveChangesAsync();
                return rows > 0;
            }
            else { return false; }
        }
    }
}
