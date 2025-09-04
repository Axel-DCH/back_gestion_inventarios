using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FABESAN.Inventario.Core.DTOs
{
	public class DetalleSolicitudSalidaDTO
	{
		public int DetalleSolicitudSalidaId { get; set; }

		public int? SolicitudSalidaId { get; set; }

		public int? MaterialId { get; set; }

		public float? DssCantidadSolicitada { get; set; }

		public float? DssCantidadRetornada { get; set; }

		public bool? DssMaterialRetornable { get; set; }

		public bool? DssDevolucionEstado { get; set; }

        public DateTime? FechaInicial { get; set; }

        public DateTime? FechaDevolucion { get; set; }

        public int? DiasPrestamo { get; set; }
    }

	public class DetalleSolicitudSalidaPostDTO
	{
		public int? SolicitudSalidaId { get; set; }

		public int? MaterialId { get; set; }

		public float? DssCantidadSolicitada { get; set; }

		public bool? DssMaterialRetornable { get; set; }

        public DateTime? FechaInicial { get; set; }

        public int? DiasPrestamo { get; set; }
    }
    public  class DetalleSolicitudSalidaSQLDTO
    {
        public int DetalleSolicitudSalidaId { get; set; }

        public string? M_descripcion { get; set; }

        public string? Categoria_descripcion { get; set; }

        public string? Marca_descripcion { get; set; }

        public string? Modelo_descripcion { get; set; }

        public float? DssCantidadSolicitada { get; set; }

        public float? DssCantidadRetornada { get; set; }

        public float? DssCantidadActual { get; set; }

        public bool? DssDevolucionEstado { get; set; }

        public bool? DssMaterialRetornable { get; set; }

        public DateTime? FechaInicial { get; set; }

        public DateTime? FechaDevolucion { get; set; }

        public int? DiasPrestamo { get; set; }

        public string? ImagenURL { get; set; }
    }
    public class DetalleSalidaSQLBasicDTO
    {
        public int DetalleSolicitudSalidaId { get; set; }

        public string? M_descripcion { get; set; }

        public int? MaterialId { get; set; }

        public int? CategoriaId { get; set; }

        public int? MarcaId { get; set; }

        public int? ModeloId { get; set; }

        public bool? mEstado { get; set; }

        public float? mCantidadOriginal { get; set; }

        public float? mCantidadStock { get; set; }

        public float? mLimitePeticion { get; set; }

        public DateTime? fechaResgistro { get; set; }

        public DateTime? fechaActualizacion { get; set; }

        public string? observación { get; set; }

        public string? imageMaterial { get; set; }

        public int? unidadId { get; set; } 

        public bool? MRetornable { get; set; }

        public float? cantidadSolicitada { get; set; }
    }
}
