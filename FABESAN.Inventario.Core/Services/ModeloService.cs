using FABESAN.Inventario.Core.DTOs;
using FABESAN.Inventario.Core.Entities;
using FABESAN.Inventario.Core.Interfaces;
using FABESAN.Inventario.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FABESAN.Inventario.Core.Services
{
    public class ModeloService : IModeloService
    {
        private readonly IModeloRepository _modeloRepository;

        public ModeloService(IModeloRepository modeloRepository)
        {
            _modeloRepository = modeloRepository;
        }

        public async Task<IEnumerable<ModeloDTO>> GetAll()
        {
            var modelos = await _modeloRepository.GetAll();
            var modelosDTO = new List<ModeloDTO>();

            foreach (var modelo in modelos)
            {
                var modeloDTO = new ModeloDTO();
                modeloDTO.ModeloId = modelo.ModeloId;
                modeloDTO.ModeloDescripcion = modelo.ModeloDescripcion;

                modelosDTO.Add(modeloDTO);
            }
            return modelosDTO;
        }

        public async Task<ModeloDTO> GetById(int id)
        {
            var modelo = await _modeloRepository.GetById(id);
            if (modelo == null)
            {
                return null;
            }

            var modeloDTO = new ModeloDTO()
            {
                ModeloId = modelo.ModeloId,
                ModeloDescripcion = modelo?.ModeloDescripcion,
            };
            return modeloDTO;
        }

        public async Task<bool> Insert(ModeloInsertDTO modeloInsertDTO)
        {
            var modelo = new Modelo();
            modelo.ModeloDescripcion = modeloInsertDTO.ModeloDescripcion;

            var result = await _modeloRepository.Insert(modelo);
            return result;
        }

        public async Task<bool> Update(ModeloDTO modeloDTO)
        {
            var modelo = await _modeloRepository.GetById(modeloDTO.ModeloId);
            if (modelo == null)
                return false;
            modelo.ModeloId = modeloDTO.ModeloId;
            modelo.ModeloDescripcion = modeloDTO.ModeloDescripcion;

            var result = await _modeloRepository.Update(modelo);
            return result;
        }

        public async Task<bool> Delete(int id)
        {
            var modelo = await _modeloRepository.GetById(id);
            if (modelo == null) return false;
            var result = await _modeloRepository.Delete(id);
            return result;
        }
    }

}
