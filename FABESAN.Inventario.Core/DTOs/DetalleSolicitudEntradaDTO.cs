using System;
using System.Collections.Generic;

namespace FABESAN.Inventario.Core.DTOs;

public class DetalleSolicitudEntradaDTO
{
    public int DetalleSolicitudEntradaId { get; set; }

    public int? SolicitudEntradaId { get; set; }

    public int? MaterialId { get; set; }

    public float? DseCantidadEntrante { get; set; }
}

public class DSEPostDTO
{
    public int? SolicitudEntradaId { get; set; }

    public int? MaterialId { get; set; }

    public float? DseCantidadEntrante { get; set; }
}

public class DSEUpdateDTO
{
    public int DetalleSolicitudEntradaId { get; set; }

    public int? SolicitudEntradaId { get; set; }

    public int? MaterialId { get; set; }

    public float? DseCantidadEntrante { get; set; }
}

public class DetalleDTO
{
    public string? NombreProducto { get; set; }

    public string? NombCategoria { get; set; }

    public string? Descripcion {  get; set; }

    public string? Marca {  get; set; }

    public string? Modelo {  get; set; }

    public string? Unidad { get; set; }

    public float? CantEntrante { get; set; }

    public float? CantActual { get; set; }
}
public class DetalleSolicitudEntradaDTOSQL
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