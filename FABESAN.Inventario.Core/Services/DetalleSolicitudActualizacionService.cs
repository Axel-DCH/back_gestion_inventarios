using FABESAN.Inventario.Core.DTOs;
using FABESAN.Inventario.Core.Entities;
using FABESAN.Inventario.Core.Interfaces;
using FABESAN.Inventario.Core.InterfacesServices;
using FABESAN.Inventario.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FABESAN.Inventario.Core.Services
{
    public class DetalleSolicitudActualizacionService : IDetalleSolicitudActualizacionService
    {
        private readonly IDetalleSolicitudActualizacionRepository _detalleSolicitudActualizacionRepository;
        public DetalleSolicitudActualizacionService(IDetalleSolicitudActualizacionRepository detalleSolicitudActualizacionRepository)
        {
            _detalleSolicitudActualizacionRepository = detalleSolicitudActualizacionRepository;
        }
        public async Task<IEnumerable<DetalleSolicitudActualizacionDTO>> GetDetalleSolicitudActualizacion()
        {
            var detalles = await _detalleSolicitudActualizacionRepository.GetDetalleSolicitudActualizacion();
            return (detalles.Any()) ? detalles.Select(det => new DetalleSolicitudActualizacionDTO
            {
                DetalleSolicitudActualizacionId = det.DetalleSolicitudActualizacionId,
                SolicitudActualizacionId = det.SolicitudActualizacionId,
                MaterialId = det.MaterialId,
                DsaValorAnterior = det.DsaValorAnterior,
                DsaValorEntrante = det.DsaValorEntrante,
            }) : Enumerable.Empty<DetalleSolicitudActualizacionDTO>();
        }
        public async Task<DetalleSolicitudActualizacionDTO?> GetDetalleSolicitudActualizacionById(int id)
        {
            var detalle = await _detalleSolicitudActualizacionRepository.GetDetalleSolicitudActualizacionById(id);
            return (detalle != null) ? new DetalleSolicitudActualizacionDTO
            {
                DetalleSolicitudActualizacionId = detalle.DetalleSolicitudActualizacionId,
                SolicitudActualizacionId = detalle.SolicitudActualizacionId,
                MaterialId = detalle.MaterialId,
                DsaValorAnterior = detalle.DsaValorAnterior,
                DsaValorEntrante = detalle.DsaValorEntrante,
            } : null;
        }
        public async Task<bool> InsertDetalleSolicitudActualizacion(DetalleSolicitudActualizacionPostDTO detalleSolicitudActualizacionPostDTO)
        {
            return await _detalleSolicitudActualizacionRepository.InsertDetalleSolicitudActualizacion(new DetalleSolicitudActualizacion
            {
                SolicitudActualizacionId = detalleSolicitudActualizacionPostDTO.SolicitudActualizacionId,
                MaterialId = detalleSolicitudActualizacionPostDTO.MaterialId,
                DsaValorAnterior = detalleSolicitudActualizacionPostDTO.DsaValorAnterior,
                DsaValorEntrante = detalleSolicitudActualizacionPostDTO.DsaValorEntrante
            });
        }
        public async Task<bool> Update(DetalleSolicitudActualizacionDTO detalleSolicitudActualizacionDTO)
        {
            return await _detalleSolicitudActualizacionRepository.Update(new DetalleSolicitudActualizacion
            {
                DetalleSolicitudActualizacionId = detalleSolicitudActualizacionDTO.DetalleSolicitudActualizacionId,
                SolicitudActualizacionId = detalleSolicitudActualizacionDTO.SolicitudActualizacionId,
                MaterialId = detalleSolicitudActualizacionDTO.MaterialId,
                DsaValorAnterior = detalleSolicitudActualizacionDTO.DsaValorAnterior,
                DsaValorEntrante = detalleSolicitudActualizacionDTO.DsaValorEntrante
            });
        }
        public async Task<bool> Delete(int id)
        {
            return await _detalleSolicitudActualizacionRepository.Delete(id);
        }

        public async Task<IEnumerable<DetalleSolicitudActualizacionSQLDTO>> GetDetalleSolicitudActualizacionByIdAsync(int SolicitudActualizacionId)
        {
            var detalles = await _detalleSolicitudActualizacionRepository.GetDetalleSolicitudActualizacionByIdAsync(SolicitudActualizacionId);

            return (detalles.Any()) ? detalles.Select(x => new DetalleSolicitudActualizacionSQLDTO()
            {
                DetalleSolicitudActualizacionId = x.DetalleSolicitudActualizacionId,
                M_descripcion = x.M_descripcion,
                M_Estado = x.M_Estado,
                SA_descripcion = x.SA_descripcion,
                Categoria_descripcion = x.Categoria_descripcion,
                Marca_descripcion = x.Marca_descripcion,
                Modelo_descripcion = x.Modelo_descripcion,
                Unidad_descripcion = x.Unidad_descripcion,
                MCantidadStock = x.MCantidadStock,
                FechaActualizacion = x.FechaActualizacion,
                FechaRegistro = x.FechaRegistro,
                ImagenURL = x.ImagenURL,
            }) : Enumerable.Empty<DetalleSolicitudActualizacionSQLDTO>();
        }
    }
}

