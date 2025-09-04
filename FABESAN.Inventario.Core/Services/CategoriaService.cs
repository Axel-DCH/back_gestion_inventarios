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
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _categoriaRepository;

        public CategoriaService(ICategoriaRepository categoriaRepository)
        {
            _categoriaRepository = categoriaRepository;
        }

        public async Task<IEnumerable<CategoriaDTO>> GetAll()
        {
            var categorias = await _categoriaRepository.GetAll();
            var categoriasDTO = new List<CategoriaDTO>();

            foreach (var categoria in categorias)
            {
                var categoriaDTO = new CategoriaDTO();
                categoriaDTO.CategoriaId = categoria.CategoriaId;
                categoriaDTO.CategoriaDescripcion = categoria.CategoriaDescripcion;

                categoriasDTO.Add(categoriaDTO);
            }
            return categoriasDTO;
        }

        public async Task<CategoriaDTO> GetById(int id)
        {
            var categoria = await _categoriaRepository.GetById(id);
            if (categoria == null)
            {
                return null;
            }

            var categoriaDTO = new CategoriaDTO()
            {
                CategoriaId = categoria.CategoriaId,
                CategoriaDescripcion = categoria?.CategoriaDescripcion,
            };
            return categoriaDTO;
        }

        public async Task<bool> Insert(CategoriaInsertDTO categoriaInsertDTO)
        {
            var categoria = new Categoria();
            categoria.CategoriaDescripcion = categoriaInsertDTO.CategoriaDescripcion;

            var result = await _categoriaRepository.Insert(categoria);
            return result;
        }

        public async Task<bool> Update(CategoriaDTO categoriaDTO)
        {
            var categoria = await _categoriaRepository.GetById(categoriaDTO.CategoriaId);
            if (categoria == null)
                return false;
            categoria.CategoriaId = categoriaDTO.CategoriaId;
            categoria.CategoriaDescripcion = categoriaDTO.CategoriaDescripcion;

            var result = await _categoriaRepository.Update(categoria);
            return result;
        }

        public async Task<bool> Delete(int id)
        {
            var categoria = await _categoriaRepository.GetById(id);
            if (categoria == null) return false;
            var result = await _categoriaRepository.Delete(id);
            return result;
        }
    }

}
