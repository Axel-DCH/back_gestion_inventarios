using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FABESAN.Inventario.Core.DTOs
{
	public class SolicitudSalidaDTO
	{
		public int SolicitudSalidaId { get; set; }

		public int? UsuarioId { get; set; }

		public int? TipoProyectoId { get; set; }

		public string? SsDescripcion { get; set; }

		public int? SsResolucionEstado { get; set; }

		public string? SsResolucionRespuesta { get; set; }

		public bool? SsEstado { get; set; }

		public DateTime? FechaRegistro { get; set; }

		public DateTime? FechaActualizacion { get; set; } = null!;
	}

	public class SolicitudSalidaPostDTO
	{

		public int? UsuarioId { get; set; }

		public int? TipoProyectoId { get; set; }

		public string? SsDescripcion { get; set; }

		public int? SsResolucionEstado { get; set; }

		public string? SsResolucionRespuesta { get; set; }

		public bool? SsEstado { get; set; }

		public DateTime? FechaRegistro { get; set; }

		public DateTime? FechaActualizacion { get; set; } = null!;
	}
    public class SalidaSQLDetalleDTO
    {
        public int SolicitudSalidaId { get; set; }

        public string? NombreUsuario { get; set; }

        public string? ApellidoUsuario { get; set; }

        public string? NombTipProyecto { get; set; }

        public int? SsResolucionEstado { get; set; }

        public string? SsResolucionRespuesta { get; set; }
        public DateTime? FechaRegistro { get; set; }

        public DateTime FechaActualizacion { get; set; }

        public string? SsDescripcion { get; set; }
    }
	public class UpdateSalidaEstDTO
	{
        public int SolicitudSalidaId { get; set; }

        public int? SsResolucionEstado { get; set; }
    }

	public class ListDevolucionDTO 
	{
        public int SolicitudSalidaId { get; set; }
    }
}
