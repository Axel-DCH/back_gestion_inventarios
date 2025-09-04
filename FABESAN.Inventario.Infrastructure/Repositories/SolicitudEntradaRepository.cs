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
    public class SolicitudEntradaRepository : ISolicitudEntradaRepository
    {
        private readonly FabLabInventarioContext _context;

        public SolicitudEntradaRepository(FabLabInventarioContext context)
        {
            _context = context;
        }

        public async Task<SolicitudEntrada?> getById(int id)
        {
            var search = await _context.SolicitudEntrada.FindAsync(id);
            return (search != null) ? search : null;
        }

        public async Task<IEnumerable<SolicitudEntrada>> GetAllFechaRec()
        {
            var search = await _context.SolicitudEntrada.Where(x => x.SeEstado == true)
                .OrderByDescending(x => x.FechaRegistro).ToListAsync();
            return (search.Any()) ? search : Enumerable.Empty<SolicitudEntrada>();
        }

        public async Task<IEnumerable<SolicitudEntrada>> getAll()
        {
            var search = await _context.SolicitudEntrada.ToListAsync();
            return (search.Any()) ? search : Enumerable.Empty<SolicitudEntrada>();
        }

        public async Task<int?> insert(SolicitudEntrada se)
        {
            _context.SolicitudEntrada.Add(se);
            int rows = await _context.SaveChangesAsync();

            if (rows > 0)
            {
                // Obtener el ID generado
                int? idGenerado = se.SolicitudEntradaId;
                return idGenerado;
            }

            return null;
        }

        public async Task<bool> update(SolicitudEntrada se)
        {
            _context.Update(se);
            int rows = await _context.SaveChangesAsync();
            return rows > 0;
        }

        public async Task<bool> delete(int id)
        {
            var search = await _context.SolicitudEntrada.FindAsync(id);
            if (search != null)
            {
                _context.SolicitudEntrada.Remove(search);
                int rows = await _context.SaveChangesAsync();
                return rows > 0;
            }
            else { return false; }
        }
    }
}
