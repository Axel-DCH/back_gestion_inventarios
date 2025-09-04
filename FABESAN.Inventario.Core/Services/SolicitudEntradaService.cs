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
    public class SolicitudEntradaService : ISolicitudEntradaService
    {
        private readonly ISolicitudEntradaRepository _repository;

        public SolicitudEntradaService(ISolicitudEntradaRepository repository)
        {
            _repository = repository;
        }

        public async Task<SolicitudEntradaDTO?> getById(int id)
        {
            var solicitud = await _repository.getById(id);
            return (solicitud != null) ? new SolicitudEntradaDTO
            {
                SolicitudEntradaId = solicitud.SolicitudEntradaId,
                UsuarioId = solicitud.UsuarioId,
                SeDescripcion = solicitud.SeDescripcion,
                SeEstado = solicitud.SeEstado,
                FechaRegistro = solicitud.FechaRegistro,
                FechaActualizacion = solicitud.FechaActualizacion
            } : null;
        }
        public async Task<IEnumerable<SolicitudEntradaDTO>> GetAllFechaRec()
        {
            var solicitudes = await _repository.GetAllFechaRec();
            return (solicitudes.Any()) ? solicitudes.Select(x => new SolicitudEntradaDTO()
            {
                SolicitudEntradaId = x.SolicitudEntradaId,
                UsuarioId = x.UsuarioId,
                SeDescripcion = x.SeDescripcion,
                SeEstado = x.SeEstado,
                FechaRegistro = x.FechaRegistro,
                FechaActualizacion = x.FechaActualizacion
            }) : Enumerable.Empty<SolicitudEntradaDTO>();
        }

        public async Task<IEnumerable<SolicitudEntradaDTO>> getAll()
        {
            var solicitudes = await _repository.getAll();
            return (solicitudes.Any()) ? solicitudes.Select(x => new SolicitudEntradaDTO()
            {
                SolicitudEntradaId = x.SolicitudEntradaId,
                UsuarioId = x.UsuarioId,
                SeDescripcion = x.SeDescripcion,
                SeEstado = x.SeEstado,
                FechaRegistro = x.FechaRegistro,
                FechaActualizacion = x.FechaActualizacion
            }) : Enumerable.Empty<SolicitudEntradaDTO>();
        }

        public async Task<int?> post(SEPostDTO postDTO)
        {
            return await _repository.insert(new SolicitudEntrada
            {
                UsuarioId = postDTO.UsuarioId,
                SeDescripcion = postDTO.SeDescripcion,
                SeEstado = postDTO.SeEstado,
                FechaRegistro = DateTime.Now,
                FechaActualizacion = DateTime.Now,
            });
        }

        public async Task<bool> update(SEUpdateDTO updateDTO)
        {
            var solicitudEntrada = await _repository.getById(updateDTO.SolicitudEntradaId);

            // Actualizar las propiedades necesarias
            solicitudEntrada.UsuarioId = updateDTO.UsuarioId;
            solicitudEntrada.SeDescripcion = updateDTO.SeDescripcion;
            solicitudEntrada.SeEstado = updateDTO.SeEstado;
            solicitudEntrada.FechaActualizacion = DateTime.Now;

            return await _repository.update(solicitudEntrada);
        }

        public async Task<bool> delete(int id)
        {
            return await _repository.delete(id);
        }
    }
}
