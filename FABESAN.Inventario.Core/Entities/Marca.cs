using System;
using System.Collections.Generic;

namespace FABESAN.Inventario.Core.Entities;

public partial class Marca
{
    public int MarcaId { get; set; }

    public string? MarcaDescripcion { get; set; }

    public virtual ICollection<Material> Material { get; set; } = new List<Material>();
}
