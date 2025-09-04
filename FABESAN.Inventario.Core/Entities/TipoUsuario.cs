using System;
using System.Collections.Generic;

namespace FABESAN.Inventario.Core.Entities;

public partial class TipoUsuario
{
    public int TipoUsuarioId { get; set; }

    public string? TuDescripcion { get; set; }

    public virtual ICollection<Usuario> Usuario { get; set; } = new List<Usuario>();
}
