using System;
using System.Collections.Generic;

namespace FABESAN.Inventario.Core.Entities;

public partial class SolicitudEntrada
{
    public int SolicitudEntradaId { get; set; }

    public int? UsuarioId { get; set; }

    public string? SeDescripcion { get; set; }

    public bool? SeEstado { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public DateTime FechaActualizacion { get; set; }

    public virtual ICollection<DetalleSolicitudEntrada> DetalleSolicitudEntrada { get; set; } = new List<DetalleSolicitudEntrada>();

    public virtual Usuario? Usuario { get; set; }
}
