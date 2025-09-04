using System;
using System.Collections.Generic;

namespace FABESAN.Inventario.Core.DTOs;

public partial class UsuarioDTO
{
    public int UsuarioId { get; set; }

    public int? TipoUsuarioId { get; set; }

    public int? TipoGradoId { get; set; }

    public string? UNombre { get; set; }

    public string? UApellido { get; set; }

    public string? UCodigo { get; set; }

    public string? UCorreo { get; set; }

    public bool? UEstado { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public DateTime? FechaActualizacion { get; set; }
}

public partial class UPostDTO
{
    public int? TipoUsuarioId { get; set; }

    public int? TipoGradoId { get; set; }

    public string? UNombre { get; set; }

    public string? UApellido { get; set; }

    public string? UCodigo { get; set; }

    public string? UCorreo { get; set; }

    public bool? UEstado { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public DateTime? FechaActualizacion { get; set; }
}

public partial class UUpdateDTO
{
    public int UsuarioId { get; set; }

    public int? TipoUsuarioId { get; set; }

    public int? TipoGradoId { get; set; }

    public string? UNombre { get; set; }

    public string? UApellido { get; set; }

    public string? UCodigo { get; set; }

    public string? UCorreo { get; set; }

    public bool? UEstado { get; set; }

    public DateTime? FechaActualizacion { get; set; }
}

public partial class UUpdatePasswordDTO
{
    public int UsuarioId { get; set; }

    public string? UCodigo { get; set; }
}

public partial class UsuarioAuthResponseDTO
{
    public int UsuarioId { get; set; }

    public int? TipoUsuarioId { get; set; }

    public int? TipoGradoId { get; set; }

    public string? UNombre { get; set; }

    public string? UApellido { get; set; }

    public string? UContraseña { get; set; }

    public string? UCorreo { get; set; }

    public bool? UEstado { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public DateTime? FechaActualizacion { get; set; }
}

public partial class UsuarioAuthRequestDTO
{
    public int? TipoUsuarioId { get; set; }

    public int? TipoGradoId { get; set; }

    public string? UNombre { get; set; }

    public string? UApellido { get; set; }

    public string? UContraseña { get; set; }

    public string? UCorreo { get; set; }

    public bool? UEstado { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public DateTime? FechaActualizacion { get; set; }
}

public partial class UsuarioAuthenticationDTO
{
    public string? UCorreo { get; set; }

    public string? UContraseña { get; set; }
    
}

public partial class UsuarioNombDTO
{
    public int UsuarioId { get; set; }

    public int? TipoUsuarioId { get; set; }

    public int? TipoGradoId { get; set; }

    public string? UNombre { get; set; }

    public string? UApellido { get; set; }
}

public partial class UsuarioChangePasswordDTO
{
    public int UsuarioId { get; set; }

    public string? UNombre { get; set; }

    public string? UApellido { get; set; }

    public string? UCorreo { get; set; }

    public bool? UEstado { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public DateTime? FechaActualizacion { get; set; }
}