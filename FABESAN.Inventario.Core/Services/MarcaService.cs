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
    public class MarcaService : IMarcaService
    {
        private readonly IMarcaRepository _marcaRepository;

        public MarcaService(IMarcaRepository marcaRepository)
        {
            _marcaRepository = marcaRepository;
        }

        public async Task<IEnumerable<MarcaDTO>> GetAll()
        {
            var marcas = await _marcaRepository.GetAll();
            var marcasDTO = new List<MarcaDTO>();

            foreach (var marca in marcas)
            {
                var marcaDTO = new MarcaDTO();
                marcaDTO.MarcaId = marca.MarcaId;
                marcaDTO.MarcaDescripcion = marca.MarcaDescripcion;

                marcasDTO.Add(marcaDTO);
            }
            return marcasDTO;
        }

        public async Task<MarcaDTO> GetById(int id)
        {
            var marca = await _marcaRepository.GetById(id);
            if (marca == null)
            {
                return null;
            }

            var marcaDTO = new MarcaDTO()
            {
                MarcaId = marca.MarcaId,
                MarcaDescripcion = marca?.MarcaDescripcion,
            };
            return marcaDTO;
        }

        public async Task<bool> Insert(MarcaInsertDTO marcaInsertDTO)
        {
            var marca = new Marca();
            marca.MarcaDescripcion = marcaInsertDTO.MarcaDescripcion;

            var result = await _marcaRepository.Insert(marca);
            return result;
        }

        public async Task<bool> Update(MarcaDTO marcaDTO)
        {
            var marca = await _marcaRepository.GetById(marcaDTO.MarcaId);
            if (marca == null)
                return false;
            marca.MarcaId = marcaDTO.MarcaId;
            marca.MarcaDescripcion = marcaDTO.MarcaDescripcion;

            var result = await _marcaRepository.Update(marca);
            return result;
        }

        public async Task<bool> Delete(int id)
        {
            var marca = await _marcaRepository.GetById(id);
            if (marca == null) return false;
            var result = await _marcaRepository.Delete(id);
            return result;
        }
    }
}
