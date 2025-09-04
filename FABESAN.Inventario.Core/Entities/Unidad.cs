using System;
using System.Collections.Generic;

namespace FABESAN.Inventario.Core.Entities;

public partial class Unidad
{
    public int UnidadId { get; set; }

    public string? DescripcionUnidad { get; set; }

    public virtual ICollection<Material> Material { get; set; } = new List<Material>();
}
