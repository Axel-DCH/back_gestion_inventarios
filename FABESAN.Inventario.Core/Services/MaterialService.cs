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
    public class MaterialService : IMaterialService
    {
        private readonly IMaterialRepository _materialRepository;

        public MaterialService(IMaterialRepository materialRepository)
        {
            _materialRepository = materialRepository;
        }

        public async Task<IEnumerable<MaterialFullDTO>> GetAllFull()
        {
            var materiales = await _materialRepository.GetAllFull();

            var materialDTOFull = materiales.Select(x => new MaterialFullDTO
            {
                MaterialId = x.MaterialId,
                CategoriaId = x.CategoriaId,
                MarcaId = x.MarcaId,
                ModeloId = x.ModeloId,
                MDescripcion = x.MDescripcion,
                MEstado = x.MEstado,
                MCantidadOriginal = x.MCantidadOriginal,
                MCantidadStock = x.MCantidadStock,
                MLimitePeticion = x.MLimitePeticion,
                FechaRegistro = x.FechaRegistro,
                FechaActualizacion = x.FechaActualizacion,
                ImagenMaterial = x.ImagenMaterial,
                Observacion = x.Observacion,
                UnidadId = x.UnidadId,
                Categoria = new CategoriaDTO()
                {
                    CategoriaId = x.Categoria.CategoriaId,
                    CategoriaDescripcion = x.Categoria.CategoriaDescripcion

                },
                Marca = new MarcaDTO()
                {
                    MarcaId = x.Marca.MarcaId,
                    MarcaDescripcion = x.Marca.MarcaDescripcion
                },
                Modelo = new ModeloDTO()
                {
                    ModeloId = x.Modelo.ModeloId,
                    ModeloDescripcion = x.Modelo.ModeloDescripcion,
                },
                Unidad = new UnidadDTO()
                {
                    UnidadId = x.Unidad.UnidadId,
                    DescripcionUnidad = x.Unidad.DescripcionUnidad
                },

            });
            return materialDTOFull;
        }

        public async Task<IEnumerable<MaterialDTO>> GetAll()
        {
            var materiales = await _materialRepository.GetAll();
            var materialesDTO = new List<MaterialDTO>();

            foreach (var material in materiales)
            {
                var materialDTO = new MaterialDTO();
                materialDTO.MaterialId = material.MaterialId;
                materialDTO.CategoriaId = material.CategoriaId;
                materialDTO.MarcaId = material.MarcaId;
                materialDTO.ModeloId = material.ModeloId;
                materialDTO.MDescripcion = material.MDescripcion;
                materialDTO.MEstado = material.MEstado;
                materialDTO.MCantidadOriginal = material.MCantidadOriginal;
                materialDTO.MCantidadStock = material.MCantidadStock;
                materialDTO.MLimitePeticion = material.MLimitePeticion;
                materialDTO.FechaRegistro = material.FechaRegistro;
                materialDTO.FechaActualizacion = material.FechaActualizacion;
                materialDTO.ImagenMaterial = material.ImagenMaterial;
                materialDTO.Observacion = material.Observacion;
                materialDTO.UnidadId = material.UnidadId;

                materialesDTO.Add(materialDTO);
            }
            return materialesDTO;
        }

        public async Task<MaterialDTO> GetById(int id)
        {
            var material = await _materialRepository.GetById(id);
            if (material == null)
                return null;
            var materialDTO = new MaterialDTO()
            {
                MaterialId = material.MaterialId,
                CategoriaId = material.CategoriaId,
                ModeloId = material.ModeloId,
                MarcaId = material.MarcaId,
                MDescripcion = material.MDescripcion,
                MEstado = material.MEstado,
                MCantidadOriginal = material.MCantidadOriginal,
                MCantidadStock = material.MCantidadStock,
                MLimitePeticion = material.MLimitePeticion,
                FechaActualizacion = material.FechaActualizacion,
                FechaRegistro = material.FechaRegistro,
                Observacion = material.Observacion,
                ImagenMaterial = material.ImagenMaterial,
                UnidadId = material.UnidadId,
            };
            return materialDTO;
        }

        public async Task<int?> Insert(MaterialInsertDTO materialInsertDTO)
        {
            var material = new Material();
            material.CategoriaId = materialInsertDTO.CategoriaId;
            material.ModeloId = materialInsertDTO.ModeloId;
            material.MarcaId = materialInsertDTO.MarcaId;
            material.MDescripcion = materialInsertDTO.MDescripcion;
            material.MEstado = materialInsertDTO.MEstado;
            material.MCantidadOriginal = materialInsertDTO.MCantidadOriginal;
            material.MCantidadStock = materialInsertDTO.MCantidadStock;
            material.MLimitePeticion = materialInsertDTO.MLimitePeticion;
            material.FechaRegistro = materialInsertDTO.FechaRegistro;
            material.FechaActualizacion = materialInsertDTO.FechaActualizacion;
            material.Observacion = materialInsertDTO.Observacion;
            material.ImagenMaterial = materialInsertDTO.ImagenMaterial;
            material.UnidadId = materialInsertDTO.UnidadId;

            var result = await _materialRepository.Insert(material);
            return result;
        }

        public async Task<bool> Update(MaterialDTO materialDTO)
        {
            var material = await _materialRepository.GetById(materialDTO.MaterialId);
            if (material == null)
            {
                return false;
            }
            material.CategoriaId = materialDTO.CategoriaId;
            material.ModeloId = materialDTO.ModeloId;
            material.MarcaId = materialDTO.MarcaId;
            material.MDescripcion = materialDTO.MDescripcion;
            material.MEstado = materialDTO.MEstado;
            material.MCantidadOriginal = materialDTO.MCantidadOriginal;
            material.MCantidadStock = materialDTO.MCantidadStock;
            material.MLimitePeticion = materialDTO.MLimitePeticion;
            material.FechaRegistro = materialDTO.FechaRegistro;
            material.FechaActualizacion = materialDTO.FechaActualizacion;
            material.Observacion = materialDTO.Observacion;
            material.ImagenMaterial = materialDTO.ImagenMaterial;
            material.UnidadId = materialDTO.UnidadId;

            var result = await _materialRepository.Update(material);
            return result;
        }

        public async Task<bool> UpdateCant(MaterialUpdateCantDTO materialUpdateCantDTO)
        {
            var material = await _materialRepository.GetById(materialUpdateCantDTO.MaterialId);
            if (material == null)
            {
                return false;
            }
            float StockSum = (float)(materialUpdateCantDTO.MCantidadOriginal - material.MCantidadOriginal);  
            float  stockRel = (float)(material.MCantidadStock);
            material.MCantidadOriginal = materialUpdateCantDTO.MCantidadOriginal;
            material.MCantidadStock = stockRel + StockSum;

            var result = await _materialRepository.Update(material);
            return result;
        }

        public async Task<bool> UpdateSalida(MaterialUpdateSalidaDTO materialUpdateSalidaDTO)
        {
            var material = await _materialRepository.GetById(materialUpdateSalidaDTO.MaterialId);
            if (material == null)
            {
                return false;
            }
            material.MCantidadOriginal = materialUpdateSalidaDTO.MCantidadOriginal;
            material.MCantidadStock = materialUpdateSalidaDTO.MCantidadStock;
            material.FechaActualizacion = materialUpdateSalidaDTO.FechaActualizacion;


            var result = await _materialRepository.Update(material);
            return result;
        }

        public async Task<bool> Delete(int id)
        {
            var material = await _materialRepository.GetById(id);
            if (material == null) return false;
            var result = await _materialRepository.Delete(id);
            return result;
        }
        public async Task<IEnumerable<MaterialSQLDTO>> GetDetallesSQL()
        {
            var materiales = await _materialRepository.GetDetalleMaterial();
            var materialesDTO = new List<MaterialSQLDTO>();

            foreach (var material in materiales)
            {
                var materialDTO = new MaterialSQLDTO();
                materialDTO.MaterialId = material.MaterialId;
                materialDTO.NombCategoria = material.NombCategoria;
                materialDTO.NombMarca = material.NombMarca;
                materialDTO.NombModelo = material.NombModelo;
                materialDTO.NombUnidad = material.NombUnidad;
                materialDTO.MCantidadOriginal = material.MCantidadOriginal;
                materialDTO.MCantidadStock = material.MCantidadStock;
                materialDTO.MLimitePeticion = material.MLimitePeticion;
                materialDTO.MEstado = material.MEstado;
                materialDTO.Observacion = material.Observacion;
                materialDTO.ImagenMaterial = material.ImagenMaterial;
                materialDTO.MDescripcion = material.MDescripcion;
                materialDTO.FechaActualizacion = material.FechaActualizacion;
                materialDTO.FechaRegistro = material.FechaRegistro;

                materialesDTO.Add(materialDTO);
            }
            return materialesDTO;
        }
    }
}
