using System;
using System.Collections.Generic;

namespace FABESAN.Inventario.Core.Entities;

public partial class SolicitudSalida
{
    public int SolicitudSalidaId { get; set; }

    public int? UsuarioId { get; set; }

    public int? TipoProyectoId { get; set; }

    public string? SsDescripcion { get; set; }

    public int? SsResolucionEstado { get; set; }

    public string? SsResolucionRespuesta { get; set; }

    public bool? SsEstado { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public DateTime FechaActualizacion { get; set; }

    public virtual ICollection<DetalleSolicitudSalida> DetalleSolicitudSalida { get; set; } = new List<DetalleSolicitudSalida>();

    public virtual TipoProyecto? TipoProyecto { get; set; }

    public virtual Usuario? Usuario { get; set; }
}

public partial class SalidaSQLDetalle
{
    public int SolicitudSalidaId { get; set; }

    public string? NombreUsuario { get; set; }

    public string? ApellidoUsuario {  get; set; }

    public string? NombTipProyecto { get; set; }

    public int? SsResolucionEstado { get; set; }

    public string? SsResolucionRespuesta { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public DateTime FechaActualizacion { get; set; }

    public string? SsDescripcion { get; set; }


}

public partial class ListSSalidaDev
{
    public int SolicitudSalidaId { get; set; }
}