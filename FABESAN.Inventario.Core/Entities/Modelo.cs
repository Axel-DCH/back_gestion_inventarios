using System;
using System.Collections.Generic;

namespace FABESAN.Inventario.Core.Entities;

public partial class Modelo
{
    public int ModeloId { get; set; }

    public string? ModeloDescripcion { get; set; }

    public virtual ICollection<Material> Material { get; set; } = new List<Material>();
}
