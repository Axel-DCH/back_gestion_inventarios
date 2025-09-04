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
    public class ModeloRepository : IModeloRepository
    {
        private readonly FabLabInventarioContext _context;

        public ModeloRepository(FabLabInventarioContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Modelo>> GetAll()
        {
            return await _context.Modelo.ToListAsync();
        }

        public async Task<Modelo> GetById(int id)
        {
            return await _context.Modelo.Where(x => x.ModeloId == id).FirstOrDefaultAsync();
        }

        public async Task<bool> Insert(Modelo modelo)
        {
            await _context.Modelo.AddAsync(modelo);
            int rows = await _context.SaveChangesAsync();
            return rows > 0;
        }

        public async Task<bool> Update(Modelo modelo)
        {
            _context.Modelo.Update(modelo);
            int rows = await _context.SaveChangesAsync();
            return rows > 0;
        }

        public async Task<bool> Delete(int id)
        {
            var modelo = await _context.Modelo.FindAsync(id);
            if (modelo != null)
            {
                _context.Modelo.Remove(modelo);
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
