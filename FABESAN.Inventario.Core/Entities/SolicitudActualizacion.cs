using System;
using System.Collections.Generic;

namespace FABESAN.Inventario.Core.Entities;

public partial class SolicitudActualizacion
{
    public int SolicitudActualizacionId { get; set; }

    public int? UsuarioId { get; set; }

    public string? SaDescripcion { get; set; }

    public bool? SaEstado { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public DateTime FechaActualizacion { get; set; }

    public virtual ICollection<DetalleSolicitudActualizacion> DetalleSolicitudActualizacion { get; set; } = new List<DetalleSolicitudActualizacion>();

    public virtual Usuario? Usuario { get; set; }
}
public partial class ActualizacionSQLDetalle
{
    public int SolicitudActualizacionId { get; set; }

    public string? NombreUsuario { get; set; }

    public string? ApellidoUsuario { get; set; }

    public string? NombTipProyecto { get; set; }

    public int? SsResolucionEstado { get; set; }

    public string? SsResolucionRespuesta { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public DateTime FechaActualizacion { get; set; }

    public string? SaDescripcion { get; set; }
}