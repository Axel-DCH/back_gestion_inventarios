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
    public class MarcaRepository : IMarcaRepository
    {
        private readonly FabLabInventarioContext _context;

        public MarcaRepository(FabLabInventarioContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Marca>> GetAll()
        {
            return await _context.Marca.ToListAsync();
        }

        public async Task<Marca> GetById(int id)
        {
            return await _context.Marca.Where(x => x.MarcaId == id).FirstOrDefaultAsync();
        }

        public async Task<bool> Insert(Marca marca)
        {
            await _context.Marca.AddAsync(marca);
            int rows = await _context.SaveChangesAsync();
            return rows > 0;
        }

        public async Task<bool> Update(Marca marca)
        {
            _context.Marca.Update(marca);
            int rows = await _context.SaveChangesAsync();
            return rows > 0;
        }

        public async Task<bool> Delete(int id)
        {
            var marca = await _context.Marca.FindAsync(id);
            if (marca != null)
            {
                _context.Marca.Remove(marca);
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
