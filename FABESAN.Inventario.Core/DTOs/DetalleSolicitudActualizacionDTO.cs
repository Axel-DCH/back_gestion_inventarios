using FABESAN.Inventario.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FABESAN.Inventario.Core.DTOs
{
    public class DetalleSolicitudActualizacionDTO
    {
        public int DetalleSolicitudActualizacionId { get; set; }

        public int? SolicitudActualizacionId { get; set; }

        public int? MaterialId { get; set; }

        public float? DsaValorAnterior { get; set; }

        public float? DsaValorEntrante { get; set; }
    }

    public class DetalleSolicitudActualizacionSQLDTO
    {
        public int DetalleSolicitudActualizacionId { get; set; }

        public int? SolicitudActualizacionId { get; set; }

        public string? SA_descripcion { get; set; }

        public int? MaterialId { get; set; }

        public string? M_descripcion { get; set; }

        public string? Categoria_descripcion { get; set; }

        public string? Marca_descripcion { get; set; }

        public string? Unidad_descripcion { get; set; }

        public string? Modelo_descripcion { get; set; }

        public float? MCantidadStock { get; set; }

        public bool? M_Estado { get; set; }

        public string? ImagenURL { get; set; }

        public DateTime? FechaRegistro { get; set; }

        public DateTime? FechaActualizacion { get; set; } = null!;

        public float? DsaValorAnterior { get; set; }

        public float? DsaValorEntrante { get; set; }
    }
    public class DetalleSolicitudActualizacionPostDTO
    {
        public int? SolicitudActualizacionId { get; set; }

        public int? MaterialId { get; set; }

        public float? DsaValorAnterior { get; set; }

        public float? DsaValorEntrante { get; set; }
    }
}
