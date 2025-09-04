using System;
using System.Collections.Generic;

namespace FABESAN.Inventario.Core.Entities;

public partial class Categoria
{
    public int CategoriaId { get; set; }

    public string? CategoriaDescripcion { get; set; }

    public virtual ICollection<Material> Material { get; set; } = new List<Material>();
}
