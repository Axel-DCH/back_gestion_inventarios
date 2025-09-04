using System;
using System.Collections.Generic;

namespace FABESAN.Inventario.Core.DTOs;

public class SolicitudEntradaDTO
{
    public int SolicitudEntradaId { get; set; }

    public int? UsuarioId { get; set; }

    public string? SeDescripcion { get; set; }

    public bool? SeEstado { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public DateTime? FechaActualizacion { get; set; } = null!;
}

public class SEPostDTO
{

    public int? UsuarioId { get; set; }

    public string? SeDescripcion { get; set; }

    public bool? SeEstado { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public DateTime? FechaActualizacion { get; set; } = null!;
}

public class SEUpdateDTO
{
    public int SolicitudEntradaId { get; set; }

    public int? UsuarioId { get; set; }

    public string? SeDescripcion { get; set; }

    public bool? SeEstado { get; set; }

    public DateTime? FechaActualizacion { get; set; } = null!;
}