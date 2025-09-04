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
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly FabLabInventarioContext _context;

        public CategoriaRepository(FabLabInventarioContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Categoria>> GetAll()
        {
            return await _context.Categoria.ToListAsync();
        }

        public async Task<Categoria> GetById(int id)
        {
            return await _context.Categoria.Where(x => x.CategoriaId == id).FirstOrDefaultAsync();
        }

        public async Task<bool> Insert(Categoria categoria)
        {
            await _context.Categoria.AddAsync(categoria);
            int rows = await _context.SaveChangesAsync();
            return rows > 0;
        }

        public async Task<bool> Update(Categoria categoria)
        {
            _context.Categoria.Update(categoria);
            int rows = await _context.SaveChangesAsync();
            return rows > 0;
        }

        public async Task<bool> Delete(int id)
        {
            var categoria = await _context.Categoria.FindAsync(id);
            if (categoria != null)
            {
                _context.Categoria.Remove(categoria);
                int rows = await _context.SaveChangesAsync();
                return rows > 0;
            }
            else
            {
                return false;
            }
        }
    }

}
