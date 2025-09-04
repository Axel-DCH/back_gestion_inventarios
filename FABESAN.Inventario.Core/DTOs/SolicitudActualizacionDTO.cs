using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FABESAN.Inventario.Core.DTOs
{
    public class SolicitudActualizacionDTO
    {
        public int SolicitudActualizacionId { get; set; }

        public int? UsuarioId { get; set; }

        public string? SaDescripcion { get; set; }

        public bool? SaEstado { get; set; }

        public DateTime? FechaRegistro { get; set; }

        public DateTime? FechaActualizacion { get; set; } = null!;
    }
    public class SolicitudActualizacionPostDTO
    {
        public int? UsuarioId { get; set; }

        public string? SaDescripcion { get; set; }

        public bool? SaEstado { get; set; }

        public DateTime? FechaRegistro { get; set; }

        public DateTime? FechaActualizacion { get; set; } = null!;
    }
    public class ActualizacionSQLDetalleDTO
    {
        public int SolicitudActualizacionId { get; set; }

        public string? NombreUsuario { get; set; }

        public string? ApellidoUsuario { get; set; }

        public DateTime FechaActualizacion { get; set; }

        public string? SaDescripcion { get; set; }
    }
}