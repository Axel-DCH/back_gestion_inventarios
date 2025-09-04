using System;
using System.Collections.Generic;

namespace FABESAN.Inventario.Core.Entities;

public partial class DetalleSolicitudEntrada
{
    public int DetalleSolicitudEntradaId { get; set; }

    public int? SolicitudEntradaId { get; set; }

    public int? MaterialId { get; set; }

    public float? DseCantidadEntrante { get; set; }

    public virtual Material? Material { get; set; }

    public virtual SolicitudEntrada? SolicitudEntrada { get; set; }
}

public partial class DetalleSolicitudEntradaSQL
{
    public int Solicitud_Entrada_id { get; set; }
    public string? M_descripcion { get; set; }
    public string? Categoria_descripcion { get; set; }
    public string? Observacion { get; set; }
    public float DSE_cantidad_entrante { get; set; }
    public float M_cantidad_original { get; set; }
    public float M_cantidad_stock { get; set; }
    public string? Marca_descripcion { get; set; }
    public string? Modelo_descripcion { get; set; }
    public string? Descripcion_Unidad { get; set; }
    public string? Imagen_Material { get; set; }
}
