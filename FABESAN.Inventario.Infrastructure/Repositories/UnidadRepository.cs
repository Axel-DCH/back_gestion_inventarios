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
    public class UnidadRepository : IUnidadRepository
    {
        private readonly FabLabInventarioContext _fabLabInventarioContext;

        public UnidadRepository(FabLabInventarioContext fabLabInventarioContext)
        {
            _fabLabInventarioContext = fabLabInventarioContext;
        }

        public async Task<IEnumerable<Unidad>> GetAll()
        {
            return await _fabLabInventarioContext.Unidad.ToListAsync();
        }

        public async Task<Unidad> GetById(int id)
        {
            return await _fabLabInventarioContext.Unidad.Where(x => x.UnidadId == id).FirstOrDefaultAsync();
        }

        public async Task<bool> Insert(Unidad unidad)
        {
            await _fabLabInventarioContext.Unidad.AddAsync(unidad);
            int rows = await _fabLabInventarioContext.SaveChangesAsync();
            return rows > 0;
        }

        public async Task<bool> Update(Unidad unidad)
        {
            _fabLabInventarioContext.Update(unidad);
            int rows = await _fabLabInventarioContext.SaveChangesAsync();
            return rows > 0;
        }

        public async Task<bool> Delete(int id)
        {
            var unidad = await _fabLabInventarioContext.Unidad.FindAsync(id);
            if (unidad != null)
            {
                _fabLabInventarioContext.Unidad.Remove(unidad);
                int rows = await _fabLabInventarioContext.SaveChangesAsync();
                return rows > 0;
            }
            else
            {
                return false;
            }

        }


    }
}
