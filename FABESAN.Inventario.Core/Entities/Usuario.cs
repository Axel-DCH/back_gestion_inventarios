using System;
using System.Collections.Generic;

namespace FABESAN.Inventario.Core.Entities;

public partial class Usuario
{
    public int UsuarioId { get; set; }

    public int? TipoUsuarioId { get; set; }

    public int? TipoGradoId { get; set; }

    public string? UNombre { get; set; }

    public string? UApellido { get; set; }

    public string? UContraseña { get; set; }

    public string? UCorreo { get; set; }

    public bool? UEstado { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual ICollection<SolicitudActualizacion> SolicitudActualizacion { get; set; } = new List<SolicitudActualizacion>();

    public virtual ICollection<SolicitudEntrada> SolicitudEntrada { get; set; } = new List<SolicitudEntrada>();

    public virtual ICollection<SolicitudSalida> SolicitudSalida { get; set; } = new List<SolicitudSalida>();

    public virtual TipoGrado? TipoGrado { get; set; }

    public virtual TipoUsuario? TipoUsuario { get; set; }
}
