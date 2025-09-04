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
	public class SolicitudSalidaRepository : ISolicitudSalidaRepository
	{
		private readonly FabLabInventarioContext _context;

		public SolicitudSalidaRepository(FabLabInventarioContext context)
		{
			_context = context;
		}

		public async Task<SolicitudSalida?> getById(int id)
		{
			var solicitud = await _context.SolicitudSalida.FindAsync(id);
			return (solicitud != null) ? solicitud : null;
		}
		public async Task<IEnumerable<SolicitudSalida>> getAll()
		{
			var s = await _context.SolicitudSalida.ToListAsync();
			return (s.Any()) ? s : Enumerable.Empty<SolicitudSalida>();
		}
		public async Task<int?> postDetalleSolicitudSalida(SolicitudSalida d)
		{
			await _context.SolicitudSalida.AddAsync(d);
			int rows = await _context.SaveChangesAsync();

			if(rows > 0)
			{
				int? idGenerado = d.SolicitudSalidaId;
				return idGenerado;
			}

			return null;
		}
		public async Task<bool> update(SolicitudSalida d)
		{
			_context.Update(d);
			int rows = await _context.SaveChangesAsync();
			return rows > 0;
		}
		public async Task<bool> delete(int id)
		{
			var d = await _context.SolicitudSalida.FindAsync(id);
			if (d != null)
			{
				_context.SolicitudSalida.Remove(d);
				int rows = await _context.SaveChangesAsync();
				return (rows > 0);
			}
			else
			{
				return false;
			}
		}
		public async Task<IEnumerable<SalidaSQLDetalle>> GetDetalleSalida()
		{
			var result = await (from salid in _context.SolicitudSalida 
								join usua in _context.Usuario on salid.UsuarioId equals usua.UsuarioId 
								join tipP in _context.TipoProyecto on salid.TipoProyectoId equals tipP.TipoProyectoId
								where salid.SsEstado == true
                                orderby salid.FechaActualizacion descending
                                select new SalidaSQLDetalle 
								{ 
									SolicitudSalidaId = salid.SolicitudSalidaId,
									NombreUsuario = usua.UNombre,
									ApellidoUsuario = usua.UApellido,
									NombTipProyecto = tipP.TpDescripcion,
                                    SsResolucionEstado = salid.SsResolucionEstado,
                                    SsResolucionRespuesta = salid.SsResolucionRespuesta,
                                    FechaRegistro = salid.FechaRegistro,
                                    FechaActualizacion = salid.FechaActualizacion,
                                    SsDescripcion = salid.SsDescripcion
                                }).ToListAsync();
			return result;
		}

		public async Task<IEnumerable<SalidaSQLDetalle>> GetDetalleSalidaUserNormal(int id)
		{
            var result = await (from salid in _context.SolicitudSalida
                                join usua in _context.Usuario on salid.UsuarioId equals usua.UsuarioId
                                join tipP in _context.TipoProyecto on salid.TipoProyectoId equals tipP.TipoProyectoId
                                where salid.SsEstado == true && usua.UsuarioId == id
                                orderby salid.FechaActualizacion descending
                                select new SalidaSQLDetalle
                                {
                                    SolicitudSalidaId = salid.SolicitudSalidaId,
                                    NombreUsuario = usua.UNombre,
                                    ApellidoUsuario = usua.UApellido,
                                    NombTipProyecto = tipP.TpDescripcion,
                                    SsResolucionEstado = salid.SsResolucionEstado,
                                    SsResolucionRespuesta = salid.SsResolucionRespuesta,
                                    FechaRegistro = salid.FechaRegistro,
                                    FechaActualizacion = salid.FechaActualizacion,
                                    SsDescripcion = salid.SsDescripcion
                                }).ToListAsync();
            return result;
        }

        public async Task<SalidaSQLDetalle> GetDetalleDevol(int id)
        {
            var result = await (from salid in _context.SolicitudSalida
                                join usua in _context.Usuario on salid.UsuarioId equals usua.UsuarioId
                                join tipP in _context.TipoProyecto on salid.TipoProyectoId equals tipP.TipoProyectoId
                                where salid.SsEstado == true && salid.SolicitudSalidaId == id
                                orderby salid.FechaActualizacion descending
                                select new SalidaSQLDetalle
                                {
                                    SolicitudSalidaId = salid.SolicitudSalidaId,
                                    NombreUsuario = usua.UNombre,
                                    ApellidoUsuario = usua.UApellido,
                                    NombTipProyecto = tipP.TpDescripcion,
                                    SsResolucionEstado = salid.SsResolucionEstado,
                                    SsResolucionRespuesta = salid.SsResolucionRespuesta,
                                    FechaActualizacion = salid.FechaActualizacion,
                                    SsDescripcion = salid.SsDescripcion,
                                    FechaRegistro = salid.FechaRegistro
                                }).FirstOrDefaultAsync(); // Cambiado a FirstOrDefaultAsync() para obtener un solo resultado

            return result;
        }


        public async Task<IEnumerable<int>> ObtenerIdsDeSolicitudesDeSalidaDistintos()
        {
            var resultado = await (
                from solicitudSalida in _context.SolicitudSalida
                join detalleSolicitudSalida in _context.DetalleSolicitudSalida on solicitudSalida.SolicitudSalidaId equals detalleSolicitudSalida.SolicitudSalidaId
                join material in _context.Material on detalleSolicitudSalida.MaterialId equals material.MaterialId
                where _context.DetalleSolicitudSalida
                    .Where(detalleSolicitudSalida2 => detalleSolicitudSalida2.SolicitudSalidaId == solicitudSalida.SolicitudSalidaId && detalleSolicitudSalida2.DssMaterialRetornable == true && detalleSolicitudSalida2.DssDevolucionEstado == false)
                    .Count() > 0
                && solicitudSalida.SsResolucionEstado == 3
                select solicitudSalida.SolicitudSalidaId)
                .Distinct()
                .ToListAsync();

            return resultado;
        }
    }
}
