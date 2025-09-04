using System;
using System.Collections.Generic;

namespace FABESAN.Inventario.Core.DTOs;

public class TipoUsuarioDTO
{
    public int TipoUsuarioId { get; set; }

    public string? TuDescripcion { get; set; }
}

public class TUPostDTO
{
    public string? TuDescripcion { get; set; }
}

public class TUUpdateDTO
{
    public int TipoUsuarioId { get; set; }

    public string? TuDescripcion { get; set; }
}