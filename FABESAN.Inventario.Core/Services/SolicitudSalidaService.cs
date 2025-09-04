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
	public class SolicitudSalidaService : ISolicitudSalidaService
	{
		private readonly ISolicitudSalidaRepository _repository;

		public SolicitudSalidaService(ISolicitudSalidaRepository repository)
		{
			_repository = repository;
		}

		public async Task<SolicitudSalidaDTO?> getById(int id)
		{
			var solicitud = await _repository.getById(id);
			return (solicitud != null) ? new SolicitudSalidaDTO
			{
				SolicitudSalidaId = solicitud.SolicitudSalidaId,
				UsuarioId = solicitud.UsuarioId,
				FechaActualizacion = solicitud.FechaActualizacion,
				FechaRegistro = solicitud.FechaRegistro,
				SsDescripcion = solicitud.SsDescripcion,
				SsEstado = solicitud.SsEstado,
				SsResolucionEstado = solicitud.SsResolucionEstado,
				SsResolucionRespuesta = solicitud.SsResolucionRespuesta,
				TipoProyectoId = solicitud.TipoProyectoId

			} : null;
		}
		public async Task<IEnumerable<SolicitudSalidaDTO>> getAll()
		{
			var solicitudes = await _repository.getAll();
			return (solicitudes.Any()) ? solicitudes.Select(t => new SolicitudSalidaDTO
			{
				SolicitudSalidaId = t.SolicitudSalidaId,
				UsuarioId = t.UsuarioId,
				FechaActualizacion = t.FechaActualizacion,
				FechaRegistro = t.FechaRegistro,
				SsDescripcion = t.SsDescripcion,
				SsEstado = t.SsEstado,
				SsResolucionEstado = t.SsResolucionEstado,
				SsResolucionRespuesta = t.SsResolucionRespuesta,
				TipoProyectoId = t.TipoProyectoId
			}) : Enumerable.Empty<SolicitudSalidaDTO>();
		}

		public async Task<IEnumerable<ListDevolucionDTO>> getListDev()
		{
			var result = await _repository.ObtenerIdsDeSolicitudesDeSalidaDistintos();
			return (result.Any()) ? result.Select(t => new ListDevolucionDTO
			{
                SolicitudSalidaId = t
            }) : Enumerable.Empty<ListDevolucionDTO>();
		}

		public async Task<int?> post(SolicitudSalidaPostDTO solicitudSalidaPostDTO)
		{
			var fechaRegistro = DateTime.Now;
			return await _repository.postDetalleSolicitudSalida(new SolicitudSalida
			{
				UsuarioId = solicitudSalidaPostDTO.UsuarioId,
				FechaActualizacion = fechaRegistro,
				FechaRegistro = fechaRegistro,
				SsDescripcion = solicitudSalidaPostDTO.SsDescripcion,
				SsEstado = solicitudSalidaPostDTO.SsEstado,
				SsResolucionEstado = solicitudSalidaPostDTO.SsResolucionEstado,
				SsResolucionRespuesta = solicitudSalidaPostDTO.SsResolucionRespuesta,
				TipoProyectoId = solicitudSalidaPostDTO.TipoProyectoId,
			});
		}
		public async Task<bool> update(SolicitudSalidaDTO solicitudSalidaDTO)
		{
			var fechaActualizacion = DateTime.Now;
			return await _repository.update(new SolicitudSalida
			{
				SolicitudSalidaId = solicitudSalidaDTO.SolicitudSalidaId,
				UsuarioId = solicitudSalidaDTO.UsuarioId,
				FechaActualizacion = fechaActualizacion,
				FechaRegistro = solicitudSalidaDTO.FechaRegistro,
				SsDescripcion = solicitudSalidaDTO.SsDescripcion,
				SsEstado = solicitudSalidaDTO.SsEstado,
				SsResolucionEstado = solicitudSalidaDTO.SsResolucionEstado,
				SsResolucionRespuesta = solicitudSalidaDTO.SsResolucionRespuesta,
				TipoProyectoId = solicitudSalidaDTO.TipoProyectoId,

			});
		}
		public async Task<bool> updateStock(UpdateSalidaEstDTO updateSalidaEstDTO)
		{
			var material = await _repository.getById(updateSalidaEstDTO.SolicitudSalidaId);

			material.SsResolucionEstado = updateSalidaEstDTO.SsResolucionEstado;
			material.SsResolucionRespuesta = "Pedido Aceptado, Acerquese al FabLab UEsan";

			return await _repository.update(material);

        }

		public async Task<bool> delete(int id)
		{
			return await _repository.delete(id);
		}

		public async Task<IEnumerable<SalidaSQLDetalleDTO>> getAllSqlDetalle()
		{
			var result = await _repository.GetDetalleSalida();
			return (result.Any()) ? result.Select(t => new SalidaSQLDetalleDTO
			{
                SolicitudSalidaId = t.SolicitudSalidaId,
                NombreUsuario = t.NombreUsuario,
                ApellidoUsuario = t.ApellidoUsuario,
                NombTipProyecto = t.NombTipProyecto,
                SsResolucionEstado = t.SsResolucionEstado,
                SsResolucionRespuesta = t.SsResolucionRespuesta,
                FechaRegistro = t.FechaRegistro,
                FechaActualizacion = t.FechaActualizacion,
                SsDescripcion = t.SsDescripcion,
            }) : Enumerable.Empty<SalidaSQLDetalleDTO>();
		}

		public async Task<IEnumerable<SalidaSQLDetalleDTO>> getAllSqlDetalleUserNormal(int id)
		{
            var result = await _repository.GetDetalleSalidaUserNormal(id);
            return (result.Any()) ? result.Select(t => new SalidaSQLDetalleDTO
            {
                SolicitudSalidaId = t.SolicitudSalidaId,
                NombreUsuario = t.NombreUsuario,
                ApellidoUsuario = t.ApellidoUsuario,
                NombTipProyecto = t.NombTipProyecto,
                SsResolucionEstado = t.SsResolucionEstado,
                SsResolucionRespuesta = t.SsResolucionRespuesta,
                FechaRegistro = t.FechaRegistro,
                FechaActualizacion = t.FechaActualizacion,
                SsDescripcion = t.SsDescripcion,
            }) : Enumerable.Empty<SalidaSQLDetalleDTO>();
        }

        public async Task<SalidaSQLDetalleDTO> GetDevo(int id)
        {
            var result = await _repository.GetDetalleDevol(id);
            return result != null ? new SalidaSQLDetalleDTO
            {
                SolicitudSalidaId = result.SolicitudSalidaId,
                NombreUsuario = result.NombreUsuario,
                ApellidoUsuario = result.ApellidoUsuario,
                NombTipProyecto = result.NombTipProyecto,
                SsResolucionEstado = result.SsResolucionEstado,
                SsResolucionRespuesta = result.SsResolucionRespuesta,
                FechaActualizacion = result.FechaActualizacion,
                SsDescripcion = result.SsDescripcion,
                FechaRegistro = result.FechaRegistro,
            } : null;
        }
    }
}
