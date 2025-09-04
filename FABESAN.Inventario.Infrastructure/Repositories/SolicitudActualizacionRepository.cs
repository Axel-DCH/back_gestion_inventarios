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
	public class SolicitudActualizacionRepository : ISolicitudActualizacionRepository
    {
        private readonly FabLabInventarioContext _context;
        public SolicitudActualizacionRepository(FabLabInventarioContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<SolicitudActualizacion>> GetSolicitudActualizacion()
        {
            var SolicitudActualizacion = await _context.SolicitudActualizacion.ToListAsync();
            return SolicitudActualizacion;
        }
        public async Task<SolicitudActualizacion> GetSolicitudActualizacionById(int id)
        {
            var SolicitudActualizacion = await _context.SolicitudActualizacion.Where(x => x.SolicitudActualizacionId == id).FirstOrDefaultAsync();
            if (SolicitudActualizacion == null)
                throw new Exception("SolicitudActualizacion not Found");
            return SolicitudActualizacion;
        }
        public async Task<int?> InsertSolicitudActualizacion(SolicitudActualizacion solicitudActualizacion)
        {
            _ = _context.SolicitudActualizacion.AddAsync(solicitudActualizacion);
            int rows = await _context.SaveChangesAsync();

            if (rows > 0)
            {
                // Obtener el ID generado
                int? idGenerado = solicitudActualizacion.SolicitudActualizacionId;
                return idGenerado;
            }

            return null;
        }

        public async Task<bool> Update(SolicitudActualizacion solicitudActualizacion)
        {
            _context.SolicitudActualizacion.Update(solicitudActualizacion);
            var countRows = await _context.SaveChangesAsync();
            return countRows > 0;
        }
        public async Task<bool> Delete(int id)
        {
            var solicitudActualizacion = await _context.SolicitudActualizacion.FindAsync(id);
            if (solicitudActualizacion == null)
                return false;

            _context.SolicitudActualizacion.Remove(solicitudActualizacion);
            var countRows = await _context.SaveChangesAsync();
            return countRows > 0;
        }
        public async Task<IEnumerable<ActualizacionSQLDetalle>> GetDetalleActualizacion()
        {
            var result = await (from actua in _context.SolicitudActualizacion
                                join usua in _context.Usuario on actua.UsuarioId equals usua.UsuarioId
                                orderby actua.FechaActualizacion descending
                                select new ActualizacionSQLDetalle
                                {
                                    SolicitudActualizacionId = actua.SolicitudActualizacionId,
                                    NombreUsuario = usua.UNombre,
                                    ApellidoUsuario = usua.UApellido,
                                    FechaActualizacion = actua.FechaActualizacion,
                                    SaDescripcion = actua.SaDescripcion,
                                }).ToListAsync();
            return result;
        }

    }
}
