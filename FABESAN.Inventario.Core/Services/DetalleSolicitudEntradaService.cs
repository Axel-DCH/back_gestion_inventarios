using FABESAN.Inventario.Core.DTOs;
using FABESAN.Inventario.Core.Entities;
using FABESAN.Inventario.Core.Interfaces;
using FABESAN.Inventario.Core.InterfacesServices;
using FABESAN.Inventario.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace FABESAN.Inventario.Core.Services
{
    public class DetalleSolicitudEntradaService : IDetalleSolicitudEntradaService
    {
        private readonly IDetalleSolicitudEntradaRepository _repository;

        public DetalleSolicitudEntradaService(IDetalleSolicitudEntradaRepository repository)
        {
            _repository = repository;
        }


        public async Task<DetalleSolicitudEntradaDTO?> getById(int id)
        {
            var detalle = await _repository.getById(id);
            return (detalle != null) ? new DetalleSolicitudEntradaDTO
            {
                DetalleSolicitudEntradaId = detalle.DetalleSolicitudEntradaId,
                SolicitudEntradaId = detalle.SolicitudEntradaId,
                MaterialId = detalle.MaterialId,
                DseCantidadEntrante = detalle.DseCantidadEntrante
            } : null;
        }

        public async Task<IEnumerable<DetalleSolicitudEntradaDTO>> getAll()
        {
            var detalles = await _repository.getAll();
            return (detalles.Any()) ? detalles.Select(x => new DetalleSolicitudEntradaDTO()
            {
                DetalleSolicitudEntradaId = x.DetalleSolicitudEntradaId,
                SolicitudEntradaId = x.SolicitudEntradaId,
                MaterialId = x.MaterialId,
                DseCantidadEntrante = x.DseCantidadEntrante
            }) : Enumerable.Empty<DetalleSolicitudEntradaDTO>();
        }

        public async Task<bool> post(DSEPostDTO postDTO)
        {
            return await _repository.insert(new DetalleSolicitudEntrada
            {
                SolicitudEntradaId = postDTO.SolicitudEntradaId,
                MaterialId = postDTO.MaterialId,
                DseCantidadEntrante = postDTO.DseCantidadEntrante,
            });
        }

        public async Task<bool> update(DSEUpdateDTO updateDTO)
        {
            var dse = await _repository.getById(updateDTO.DetalleSolicitudEntradaId);

            dse.DetalleSolicitudEntradaId = updateDTO.DetalleSolicitudEntradaId;
            dse.SolicitudEntradaId = updateDTO.SolicitudEntradaId;
            dse.MaterialId = updateDTO.MaterialId;
            dse.DseCantidadEntrante = updateDTO.DseCantidadEntrante;

            return await _repository.update(dse);
        }

        public async Task<bool> delete(int id)
        {
            return await _repository.delete(id);
        }

        public IDetalleSolicitudEntradaRepository Get_repository()
        {
            return _repository;
        }

        public async Task<IEnumerable<DetalleSolicitudEntradaDTOSQL>> GetDetalleSolicitudEntradaByIdAsync(int solicitudEntradaId)
        {
            var detalles = await _repository.GetDetalleSolicitudEntradaByIdAsync(solicitudEntradaId);

            return (detalles.Any()) ? detalles.Select(x => new DetalleSolicitudEntradaDTOSQL()
            {
                Solicitud_Entrada_id = x.Solicitud_Entrada_id,
                M_descripcion = x.M_descripcion,
                Categoria_descripcion = x.Categoria_descripcion,
                Observacion = x.Observacion,
                DSE_cantidad_entrante = x.DSE_cantidad_entrante,
                M_cantidad_original = x.M_cantidad_original,
                M_cantidad_stock = x.M_cantidad_stock,
                Marca_descripcion = x.Marca_descripcion,
                Modelo_descripcion = x.Modelo_descripcion,
                Descripcion_Unidad = x.Descripcion_Unidad,
                Imagen_Material = x.Imagen_Material,
            }) : Enumerable.Empty<DetalleSolicitudEntradaDTOSQL>();
        }
    }
    
}
