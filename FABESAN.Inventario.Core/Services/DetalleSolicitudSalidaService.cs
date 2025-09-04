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
    public class DetalleSolicitudSalidaService : IDetalleSolicitudSalidaService
	{
		private readonly IDetalleSolicitudSalidaRepository _detalleSolicitudSalidaRepository;

		public DetalleSolicitudSalidaService(IDetalleSolicitudSalidaRepository detalleSolicitudSalidaRepository)
		{
			_detalleSolicitudSalidaRepository = detalleSolicitudSalidaRepository;
		}

		public async Task<DetalleSolicitudSalidaDTO?> getById(int id)
		{
			var detalle = await _detalleSolicitudSalidaRepository.getById(id);
			return (detalle != null) ? new DetalleSolicitudSalidaDTO
			{
				DetalleSolicitudSalidaId = detalle.DetalleSolicitudSalidaId,
				SolicitudSalidaId = detalle.SolicitudSalidaId,
				MaterialId = detalle.MaterialId,
				DssCantidadRetornada = detalle.DssCantidadRetornada,
				DssCantidadSolicitada = detalle.DssCantidadSolicitada,
				DssDevolucionEstado = detalle.DssDevolucionEstado,
				DssMaterialRetornable = detalle.DssMaterialRetornable,
				FechaInicial = detalle.FechaInicial,
				FechaDevolucion = detalle.FechaDevolucion,
				DiasPrestamo = detalle.DiasPrestamo
			} : null;
		}
		public async Task<IEnumerable<DetalleSolicitudSalidaDTO>> getAll()
		{
			var detalles = await _detalleSolicitudSalidaRepository.getAll();
			return (detalles.Any()) ? detalles.Select(t => new DetalleSolicitudSalidaDTO
			{
				DetalleSolicitudSalidaId = t.DetalleSolicitudSalidaId,
				SolicitudSalidaId = t.SolicitudSalidaId,
				MaterialId = t.MaterialId,
				DssCantidadRetornada = t.DssCantidadRetornada,
				DssCantidadSolicitada = t.DssCantidadSolicitada,
				DssDevolucionEstado = t.DssDevolucionEstado,
				DssMaterialRetornable = t.DssMaterialRetornable,
				FechaInicial = t.FechaInicial,
				FechaDevolucion = t.FechaDevolucion,
				DiasPrestamo = t.DiasPrestamo,
			}) : Enumerable.Empty<DetalleSolicitudSalidaDTO>();
		}
		public async Task<bool> post(DetalleSolicitudSalidaPostDTO detalleSolicitudSalidaPostDTO)
		{
			return await _detalleSolicitudSalidaRepository.postDetalleSolicitudSalida(new DetalleSolicitudSalida
			{
				SolicitudSalidaId = detalleSolicitudSalidaPostDTO.SolicitudSalidaId,
				MaterialId = detalleSolicitudSalidaPostDTO.MaterialId,
				DssCantidadRetornada = 0,
				DssCantidadSolicitada = detalleSolicitudSalidaPostDTO.DssCantidadSolicitada,
				DssDevolucionEstado = false,
				DssMaterialRetornable = detalleSolicitudSalidaPostDTO?.DssMaterialRetornable,
				FechaInicial = DateTime.Now,
				FechaDevolucion = null,
				DiasPrestamo = detalleSolicitudSalidaPostDTO?.DiasPrestamo,

			});
		}
		public async Task<bool> update(DetalleSolicitudSalidaDTO detalleSolicitudSalidaDTO)
		{
			return await _detalleSolicitudSalidaRepository.update(new DetalleSolicitudSalida
			{
				DetalleSolicitudSalidaId  = detalleSolicitudSalidaDTO.DetalleSolicitudSalidaId,
				SolicitudSalidaId = detalleSolicitudSalidaDTO.SolicitudSalidaId,
				MaterialId = detalleSolicitudSalidaDTO.MaterialId,
				DssCantidadRetornada = detalleSolicitudSalidaDTO.DssCantidadRetornada,
				DssCantidadSolicitada = detalleSolicitudSalidaDTO.DssCantidadSolicitada,
				DssDevolucionEstado = detalleSolicitudSalidaDTO.DssDevolucionEstado,
				DssMaterialRetornable = detalleSolicitudSalidaDTO.DssMaterialRetornable,
				FechaInicial = detalleSolicitudSalidaDTO.FechaInicial,
				FechaDevolucion = detalleSolicitudSalidaDTO.FechaDevolucion,
				DiasPrestamo = detalleSolicitudSalidaDTO.DiasPrestamo
			});
		}
		public async Task<bool> delete(int id)
		{
			return await _detalleSolicitudSalidaRepository.delete(id);
		}
        public async Task<IEnumerable<DetalleSolicitudSalidaSQLDTO>> GetDetalleSolicitudSalidaByIdAsync(int solicitudSalidaId)
        {
            var detalles = await _detalleSolicitudSalidaRepository.GetDetalleSolicitudSalidaByIdAsync(solicitudSalidaId);

            return (detalles.Any()) ? detalles.Select(x => new DetalleSolicitudSalidaSQLDTO()
            {
                DetalleSolicitudSalidaId = x.DetalleSolicitudSalidaId,
                M_descripcion = x.M_descripcion,
                Categoria_descripcion = x.Categoria_descripcion,
                Marca_descripcion = x.Marca_descripcion,
                Modelo_descripcion = x.Modelo_descripcion,
                DssCantidadSolicitada = x.DssCantidadSolicitada,
                DssCantidadRetornada = x.DssCantidadRetornada,
                DssCantidadActual = x.DssCantidadActual,
                DssDevolucionEstado = x.DssDevolucionEstado,
                DssMaterialRetornable = x.DssMaterialRetornable,
                FechaInicial = x.FechaInicial,
                FechaDevolucion = x.FechaDevolucion,
                DiasPrestamo = x.DiasPrestamo,
                ImagenURL = x.ImagenURL,
            }) : Enumerable.Empty<DetalleSolicitudSalidaSQLDTO>();
        }
		public async Task<IEnumerable<DetalleSalidaSQLBasicDTO>> GetDetallesListMat(int solicitudSalidaId)
		{
			var result = await _detalleSolicitudSalidaRepository.GetDetallesSalida(solicitudSalidaId);
			return (result.Any()) ? result.Select(x => new DetalleSalidaSQLBasicDTO()
			{
                DetalleSolicitudSalidaId = x.DetalleSolicitudSalidaId,
                M_descripcion = x.M_descripcion,
                MaterialId = x.MaterialId,
                CategoriaId = x.CategoriaId,
                MarcaId = x.MarcaId,
                ModeloId = x.ModeloId,
                mEstado = x.mEstado,
                mCantidadOriginal = x.mCantidadOriginal,
                mCantidadStock = x.mCantidadStock,
                mLimitePeticion = x.mLimitePeticion,
                fechaResgistro = x.fechaResgistro,
                fechaActualizacion = x.fechaActualizacion,
                observación = x.observación,
                imageMaterial = x.imageMaterial,
                unidadId = x.unidadId,
				MRetornable = x.MRetornable,
                cantidadSolicitada = x.cantidadSolicitada

            }) : Enumerable.Empty<DetalleSalidaSQLBasicDTO>();

        }
    }
}
