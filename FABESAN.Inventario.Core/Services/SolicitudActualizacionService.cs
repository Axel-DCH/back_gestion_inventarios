using FABESAN.Inventario.Core.DTOs;
using FABESAN.Inventario.Core.Entities;
using FABESAN.Inventario.Core.Interfaces;
using FABESAN.Inventario.Core.InterfacesServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FABESAN.Inventario.Core.Services
{
    public class SolicitudActualizacionService : ISolicitudActualizacionService
    {
        private readonly ISolicitudActualizacionRepository _repository;

        public SolicitudActualizacionService(ISolicitudActualizacionRepository repository)
        {
            _repository = repository;
        }
        public async Task<SolicitudActualizacionDTO?> GetSolicitudActualizacionById(int id)
        {
            var solicitudActualizacion = await _repository.GetSolicitudActualizacionById(id);
            return (solicitudActualizacion != null) ? new SolicitudActualizacionDTO
            {
                SolicitudActualizacionId = solicitudActualizacion.SolicitudActualizacionId,
                UsuarioId = solicitudActualizacion.UsuarioId,
                SaDescripcion = solicitudActualizacion.SaDescripcion,
                SaEstado = solicitudActualizacion.SaEstado,
                FechaRegistro = solicitudActualizacion.FechaRegistro,
                FechaActualizacion = solicitudActualizacion.FechaActualizacion
            } : null;
        }
        public async Task<IEnumerable<SolicitudActualizacionDTO>> GetSolicitudActualizacion()
        {
            var solicitudActualizacion = await _repository.GetSolicitudActualizacion();
            return(solicitudActualizacion.Any()) ? solicitudActualizacion.Select(solicitudAct=>new SolicitudActualizacionDTO
            {
                SolicitudActualizacionId = solicitudAct.SolicitudActualizacionId,
                UsuarioId = solicitudAct.UsuarioId,
                SaDescripcion = solicitudAct.SaDescripcion,
                SaEstado = solicitudAct.SaEstado,
                FechaRegistro = solicitudAct.FechaRegistro,
                FechaActualizacion = solicitudAct.FechaActualizacion
            }) : Enumerable.Empty<SolicitudActualizacionDTO>();
        }
        public async Task<int?> InsertSolicitudActualizacion(SolicitudActualizacionPostDTO solicitudActualizacionPostDTO)
        {
            var ahora = DateTime.Now;
            return await _repository.InsertSolicitudActualizacion(new SolicitudActualizacion
            {
                UsuarioId = solicitudActualizacionPostDTO.UsuarioId,
                SaDescripcion = solicitudActualizacionPostDTO.SaDescripcion,
                SaEstado = solicitudActualizacionPostDTO.SaEstado,
                FechaRegistro = ahora,
                FechaActualizacion = ahora
            });
        }
        public async Task<bool> Update(SolicitudActualizacionDTO solicitudActualizacionDTO)
        {
            var ahora = DateTime.Now;
            return await _repository.Update(new SolicitudActualizacion
            {
                SolicitudActualizacionId = solicitudActualizacionDTO.SolicitudActualizacionId,
                UsuarioId = solicitudActualizacionDTO.UsuarioId,
                SaDescripcion = solicitudActualizacionDTO.SaDescripcion,
                SaEstado = solicitudActualizacionDTO.SaEstado,
                FechaRegistro = solicitudActualizacionDTO.FechaRegistro,
                FechaActualizacion = ahora
            });
        }
        public async Task<IEnumerable<ActualizacionSQLDetalleDTO>> getAllSqlDetalle()
        {
            var result = await _repository.GetDetalleActualizacion();
            return (result.Any()) ? result.Select(t => new ActualizacionSQLDetalleDTO
            {
                SolicitudActualizacionId = t.SolicitudActualizacionId,
                NombreUsuario = t.NombreUsuario,
                ApellidoUsuario = t.ApellidoUsuario,
                FechaActualizacion = t.FechaActualizacion,
                SaDescripcion = t.SaDescripcion,
            }) : Enumerable.Empty<ActualizacionSQLDetalleDTO>();
        }
        public async Task<bool> Delete(int id)
        {
            return await _repository.Delete(id);
        }
    }
}
