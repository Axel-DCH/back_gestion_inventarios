using FABESAN.Inventario.Core.Entities;
using System;
using System.Collections.Generic;

namespace FABESAN.Inventario.Core.Entities;

public partial class Material
{
    public int MaterialId { get; set; }

    public int? CategoriaId { get; set; }

    public int? MarcaId { get; set; }

    public int? ModeloId { get; set; }

    public string? MDescripcion { get; set; }

    public bool? MEstado { get; set; }

    public float? MCantidadOriginal { get; set; }

    public float? MCantidadStock { get; set; }

    public float? MLimitePeticion { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public string? Observacion { get; set; }

    public string? ImagenMaterial { get; set; }

    public int? UnidadId { get; set; }

    public virtual Categoria? Categoria { get; set; }

    public virtual ICollection<DetalleSolicitudActualizacion> DetalleSolicitudActualizacion { get; set; } = new List<DetalleSolicitudActualizacion>();

    public virtual ICollection<DetalleSolicitudEntrada> DetalleSolicitudEntrada { get; set; } = new List<DetalleSolicitudEntrada>();

    public virtual ICollection<DetalleSolicitudSalida> DetalleSolicitudSalida { get; set; } = new List<DetalleSolicitudSalida>();

    public virtual Marca? Marca { get; set; }

    public virtual Modelo? Modelo { get; set; }

    public virtual Unidad? Unidad { get; set; }
}

public partial class MaterialSQL
{
    public int MaterialId { get; set; }

    public string? NombCategoria { get; set; }

    public string? NombMarca { get; set; }

    public string? NombModelo { get; set; }

    public string? MDescripcion { get; set; }

    public bool? MEstado { get; set; }

    public float MCantidadOriginal { get; set; }

    public float MCantidadStock { get; set; }

    public float MLimitePeticion { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public string? Observacion { get; set; }

    public string? ImagenMaterial { get; set; }

    public string? NombUnidad { get; set; }
}