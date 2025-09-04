using FABESAN.Inventario.Core.Entities;
using FABESAN.Inventario.Core.Interfaces;
using FABESAN.Inventario.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace FABESAN.Inventario.Infrastructure.Repositories
{
    public class MaterialRepository : IMaterialRepository
    {
        private readonly FabLabInventarioContext _context;

        public MaterialRepository(FabLabInventarioContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Material>> GetAllFull()
        {
            return await _context.Material
                .Include(m => m.Categoria)
                .Include(x => x.Marca)
                .Include(y => y.Modelo)
                .Include(Z => Z.Unidad)
                .ToListAsync();
        }

        public async Task<IEnumerable<Material>> GetAll()
        {
            return await _context.Material.ToListAsync();
        }

        public async Task<Material> GetById(int id)
        {
            return await _context.Material.Where(x => x.MaterialId == id).FirstOrDefaultAsync();
        }

        public async Task<int?> Insert(Material material)
        {
            _context.Material.Add(material);
            int rows = await _context.SaveChangesAsync();
            if (rows > 0)
            {
                int? IdGenerado = material.MaterialId;
                return IdGenerado;
            }
            return null;
        }

        public async Task<bool> Update(Material material)
        {
            _context.Material.Update(material);
            int rows = await _context.SaveChangesAsync();
            return rows > 0;
        }

        public async Task<bool> Delete(int id)
        {
            var material = await _context.Material.FindAsync(id);
            if (material != null)
            {
                _context.Material.Remove(material);
                int rows = await _context.SaveChangesAsync();
                return rows > 0;
            }
            else
            {
                return false;
            }
        }
        public async Task<IEnumerable<MaterialSQL>> GetDetalleMaterial()
        {
            var result = await (from ma in _context.Material
                                join mod in _context.Modelo on ma.ModeloId equals mod.ModeloId
                                join cat in _context.Categoria on ma.CategoriaId equals cat.CategoriaId
                                join uni in _context.Unidad on ma.UnidadId equals uni.UnidadId
                                join mar in _context.Marca on ma.MarcaId equals mar.MarcaId
                                where ma.MEstado == true
                                select new MaterialSQL
                                {
                                    MaterialId = ma.MaterialId,
                                    NombCategoria = cat.CategoriaDescripcion,
                                    NombMarca = mar.MarcaDescripcion,
                                    NombModelo = mod.ModeloDescripcion,
                                    NombUnidad = uni.DescripcionUnidad,
                                    MDescripcion = ma.MDescripcion,
                                    MEstado = ma.MEstado,
                                    MCantidadOriginal = (float)ma.MCantidadOriginal,
                                    MCantidadStock = (float)ma.MCantidadStock,
                                    MLimitePeticion = (float)ma.MLimitePeticion,
                                    ImagenMaterial = ma.ImagenMaterial,
                                    FechaActualizacion = ma.FechaActualizacion,
                                    FechaRegistro = ma.FechaRegistro,
                                    Observacion = ma.Observacion,
                                }).ToListAsync();
            return result;
        }
    }
}
