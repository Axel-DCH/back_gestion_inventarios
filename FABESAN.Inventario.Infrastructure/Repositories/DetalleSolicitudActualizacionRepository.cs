using FABESAN.Inventario.Core.DTOs;
using FABESAN.Inventario.Core.Entities;
using FABESAN.Inventario.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FABESAN.Inventario.Infrastructure.Repositories
{
    public class DetalleSolicitudActualizacionRepository : IDetalleSolicitudActualizacionRepository
    {
        private readonly FabLabInventarioContext _context;

        public DetalleSolicitudActualizacionRepository(FabLabInventarioContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DetalleSolicitudActualizacion>> GetDetalleSolicitudActualizacion()
        {
            var detalle = await _context.DetalleSolicitudActualizacion.ToListAsync();
            return (detalle.Any()) ? detalle : Enumerable.Empty<DetalleSolicitudActualizacion>();
        }
        public async Task<DetalleSolicitudActualizacion?> GetDetalleSolicitudActualizacionById(int id)
        {
            var detalle = await _context.DetalleSolicitudActualizacion.FindAsync(id);
            return (detalle != null) ? detalle : null;
        }
        public async Task<bool> InsertDetalleSolicitudActualizacion(DetalleSolicitudActualizacion detalle)
        {
            await _context.DetalleSolicitudActualizacion.AddAsync(detalle);
            int rows = await _context.SaveChangesAsync();
            return rows > 0;
        }
        public async Task<bool> Update(DetalleSolicitudActualizacion detalle)
        {
            _context.Update(detalle);
            int rows = await _context.SaveChangesAsync();
            return rows > 0;
        }
        public async Task<bool> Delete(int id)
        {
            var detalle = await _context.DetalleSolicitudActualizacion.FindAsync(id);
            if (detalle != null)
            {
                _context.DetalleSolicitudActualizacion.Remove(detalle);
                int rows = await _context.SaveChangesAsync();
                return (rows > 0);
            }
            else
            {
                return false;
            }
        }
        public async Task<IEnumerable<DetalleSolicitudActualizacionSQL>> GetDetalleSolicitudActualizacionByIdAsync(int SolicitudActualizacionId)
        {
            var result = await (from de in _context.DetalleSolicitudActualizacion
                                join ma in _context.Material on de.MaterialId equals ma.MaterialId
                                join cat in _context.Categoria on ma.CategoriaId equals cat.CategoriaId
                                join mo in _context.Modelo on ma.ModeloId equals mo.ModeloId
                                join mar in _context.Marca on ma.MarcaId equals mar.MarcaId
                                join un in _context.Unidad on ma.UnidadId equals un.UnidadId
                                join sa in _context.SolicitudActualizacion on de.SolicitudActualizacionId equals sa.SolicitudActualizacionId
                                where de.SolicitudActualizacionId == SolicitudActualizacionId
                                select new DetalleSolicitudActualizacionSQL
                                {
                                    SolicitudActualizacionId = de.SolicitudActualizacionId,
                                    MaterialId = ma.MaterialId,
                                    M_descripcion = ma.MDescripcion,
                                    M_Estado = ma.MEstado,
                                    SA_descripcion = sa.SaDescripcion,
                                    Categoria_descripcion = cat.CategoriaDescripcion,
                                    Marca_descripcion = mar.MarcaDescripcion,
                                    Modelo_descripcion = mo.ModeloDescripcion,
                                    Unidad_descripcion = un.DescripcionUnidad,
                                    MCantidadStock = ma.MCantidadStock,
                                    FechaActualizacion = sa.FechaActualizacion,
                                    FechaRegistro = sa.FechaRegistro,
                                    ImagenURL = ma.ImagenMaterial,
                                }).ToListAsync();

            return result;
        }
    }
}
