using FABESAN.Inventario.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FABESAN.Inventario.Core.DTOs
{
    public class MaterialDTO
    {
        public int MaterialId { get; set; }

        public int? CategoriaId { get; set; }

        public int? MarcaId { get; set; }

        public int? ModeloId { get; set; }

        public string? MDescripcion { get; set; }

        public bool? MEstado { get; set; }

        public float? MCantidadOriginal { get; set; }

        public float? MCantidadStock { get; set; }

        public float? MLimitePeticion { get; set; }

        public DateTime? FechaRegistro { get; set; }

        public DateTime? FechaActualizacion { get; set; }

        public string? Observacion { get; set; }

        public string? ImagenMaterial { get; set; }

        public int? UnidadId { get; set; }
    }

    public class MaterialUpdateCantDTO
    {
        public int MaterialId { get; set; }

        public float? MCantidadOriginal { get; set; }

    }

    public class MaterialUpdateSalidaDTO
    {
        public int MaterialId { get; set; }

        public float? MCantidadOriginal { get; set; }

        public float? MCantidadStock { get; set; }

        public DateTime? FechaActualizacion { get; set; }

    }

    public class MaterialInsertDTO
    {

        public int? CategoriaId { get; set; }

        public int? MarcaId { get; set; }

        public int? ModeloId { get; set; }

        public string? MDescripcion { get; set; }

        public bool? MEstado { get; set; }

        public float? MCantidadOriginal { get; set; }

        public float? MCantidadStock { get; set; }

        public float? MLimitePeticion { get; set; }

        public DateTime? FechaRegistro { get; set; }

        public DateTime? FechaActualizacion { get; set; }

        public string? Observacion { get; set; }

        public string? ImagenMaterial { get; set; }

        public int? UnidadId { get; set; }

    }

    public class MaterialFullDTO
    {
        public int MaterialId { get; set; }

        public int? CategoriaId { get; set; }

        public int? MarcaId { get; set; }

        public int? ModeloId { get; set; }

        public string? MDescripcion { get; set; }

        public bool? MEstado { get; set; }

        public float? MCantidadOriginal { get; set; }

        public float? MCantidadStock { get; set; }

        public float? MLimitePeticion { get; set; }

        public DateTime? FechaRegistro { get; set; }

        public DateTime? FechaActualizacion { get; set; }

        public string? Observacion { get; set; }

        public string? ImagenMaterial { get; set; }

        public int? UnidadId { get; set; }

        public  CategoriaDTO Categoria { get; set; }

        public MarcaDTO Marca { get; set; }

        public ModeloDTO Modelo { get; set; }

        public  UnidadDTO Unidad { get; set; }
    }
    public class MaterialSQLDTO
    {
        public int MaterialId { get; set; }

        public string? NombCategoria { get; set; }

        public string? NombMarca { get; set; }

        public string? NombModelo { get; set; }

        public string? MDescripcion { get; set; }

        public bool? MEstado { get; set; }

        public float MCantidadOriginal { get; set; }

        public float MCantidadStock { get; set; }

        public float MLimitePeticion { get; set; }

        public DateTime? FechaRegistro { get; set; }

        public DateTime? FechaActualizacion { get; set; }

        public string? Observacion { get; set; }

        public string? ImagenMaterial { get; set; }

        public string? NombUnidad { get; set; }
    }
}
