using System;
using System.Collections.Generic;

namespace FABESAN.Inventario.Core.Entities;

public partial class TipoGrado
{
    public int TipoGradoId { get; set; }

    public string? TgDescripcion { get; set; }

    public virtual ICollection<Usuario> Usuario { get; set; } = new List<Usuario>();
}
