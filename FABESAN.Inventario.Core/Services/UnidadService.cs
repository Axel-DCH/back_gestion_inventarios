using FABESAN.Inventario.Core.DTOs;
using FABESAN.Inventario.Core.Entities;
using FABESAN.Inventario.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FABESAN.Inventario.Core.Services
{
    public class UnidadService : IUnidadService
    {
        private readonly IUnidadRepository _unidadRepository;

        public UnidadService(IUnidadRepository unidadRepository)
        {
            _unidadRepository = unidadRepository;
        }

        public async Task<IEnumerable<UnidadDTO>> GetAll()
        {
            var unidades = await _unidadRepository.GetAll();
            var unidadesDTO = new List<UnidadDTO>();

            foreach (var unidad in unidades)
            {
                var unidadDTO = new UnidadDTO();
                unidadDTO.UnidadId = unidad.UnidadId;
                unidadDTO.DescripcionUnidad = unidad.DescripcionUnidad;

                unidadesDTO.Add(unidadDTO);
            }
            return unidadesDTO;
        }

        public async Task<UnidadDTO?> GetById(int id)
        {
            var unidad = await _unidadRepository.GetById(id);
            if (unidad == null)
            {
                return null;
            }

            var unidadDTO = new UnidadDTO()
            {
                UnidadId = unidad.UnidadId,
                DescripcionUnidad = unidad.DescripcionUnidad,
            };
            return unidadDTO;
        }

        public async Task<bool> Insert(InsertUnidadDTO insertUnidadDTO)
        {
            var unidad = new Unidad();
            unidad.DescripcionUnidad = insertUnidadDTO.DescripcionUnidad;

            var result = await _unidadRepository.Insert(unidad);
            return result;
        }

        public async Task<bool> Update(UnidadDTO unidadDTO)
        {
            var unidad = await _unidadRepository.GetById(unidadDTO.UnidadId);
            if (unidad == null)
            {
                return false;
            }
            unidad.DescripcionUnidad = unidadDTO.DescripcionUnidad;
            unidad.UnidadId = unidadDTO.UnidadId;

            var result = await _unidadRepository.Update(unidad);
            return result;

        }

        public async Task<bool> Delete(int id)
        {
            var unidad = await _unidadRepository.GetById(id);
            if (unidad == null) { return false; }
            var result = await _unidadRepository.Delete(id);
            return result;
        }


    }
}
