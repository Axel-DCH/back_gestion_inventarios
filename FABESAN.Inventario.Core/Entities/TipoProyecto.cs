using FABESAN.Inventario.Core.Entities;
using System;
using System.Collections.Generic;

namespace FABESAN.Inventario.Core.Entities;

public partial class TipoProyecto
{
    public int TipoProyectoId { get; set; }

    public string? TpDescripcion { get; set; }

    public virtual ICollection<SolicitudSalida> SolicitudSalida { get; set; } = new List<SolicitudSalida>();
}
