using FABESAN.Inventario.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FABESAN.Inventario.Core.DTOs
{
    public class CategoriaDTO
    {
        public int CategoriaId { get; set; }

        public string? CategoriaDescripcion { get; set; }

    }

    public class CategoriaInsertDTO
    {

        public string? CategoriaDescripcion { get; set; }

    }
}
