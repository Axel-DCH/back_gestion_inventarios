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
    public class DetalleSolicitudEntradaRepository : IDetalleSolicitudEntradaRepository
    {
        private readonly FabLabInventarioContext _context;

        public DetalleSolicitudEntradaRepository(FabLabInventarioContext context)
        {
            _context = context;
        }

        public async Task<DetalleSolicitudEntrada?> getById(int id)
        {
            var search = await _context.DetalleSolicitudEntrada.FindAsync(id);
            return (search != null) ? search : null;
        }

        public async Task<IEnumerable<DetalleSolicitudEntrada>> getAll()
        {
            var search = await _context.DetalleSolicitudEntrada.ToListAsync();
            return (search.Any()) ? search : Enumerable.Empty<DetalleSolicitudEntrada>();
        }

        public async Task<bool> insert(DetalleSolicitudEntrada dse)
        {
            await _context.DetalleSolicitudEntrada.AddAsync(dse);
            int rows = await _context.SaveChangesAsync();
            return rows > 0;
        }

        public async Task<bool> update(DetalleSolicitudEntrada dse)
        {
            _context.Update(dse);
            int rows = await _context.SaveChangesAsync();
            return rows > 0;
        }

        public async Task<bool> delete(int id)
        {
            var search = await _context.DetalleSolicitudEntrada.FindAsync(id);
            if (search != null)
            {
                _context.DetalleSolicitudEntrada.Remove(search);
                int rows = await _context.SaveChangesAsync();
                return rows > 0;
            }
            else { return false; }
        }

        public async Task<IEnumerable<DetalleSolicitudEntradaSQL>> GetDetalleSolicitudEntradaByIdAsync(int solicitudEntradaId)
        {
            var result = await (from de in _context.DetalleSolicitudEntrada
                                join ma in _context.Material on de.MaterialId equals ma.MaterialId
                                join cat in _context.Categoria on ma.CategoriaId equals cat.CategoriaId
                                join mo in _context.Modelo on ma.ModeloId equals mo.ModeloId
                                join un in _context.Unidad on ma.UnidadId equals un.UnidadId
                                join mar in _context.Marca on ma.MarcaId equals mar.MarcaId
                                where de.SolicitudEntradaId == solicitudEntradaId
                                select new DetalleSolicitudEntradaSQL
                                {
                                    Solicitud_Entrada_id = (int)de.SolicitudEntradaId,
                                    M_descripcion = ma.MDescripcion,
                                    Categoria_descripcion = cat.CategoriaDescripcion,
                                    Observacion = ma.Observacion,
                                    DSE_cantidad_entrante = (float)de.DseCantidadEntrante,
                                    M_cantidad_original = (float)ma.MCantidadOriginal,
                                    M_cantidad_stock = (float)ma.MCantidadStock,
                                    Marca_descripcion = mar.MarcaDescripcion,
                                    Modelo_descripcion = mo.ModeloDescripcion,
                                    Descripcion_Unidad = un.DescripcionUnidad,
                                    Imagen_Material = ma.ImagenMaterial,
                                }).ToListAsync();

            return result;
        }
    }
}
