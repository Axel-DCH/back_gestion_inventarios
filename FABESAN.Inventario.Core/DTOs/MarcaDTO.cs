using FABESAN.Inventario.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FABESAN.Inventario.Core.DTOs
{
    public class MarcaDTO
    {
        public int MarcaId { get; set; }

        public string? MarcaDescripcion { get; set; }

    }

    public class MarcaInsertDTO
    {
        public string? MarcaDescripcion { get; set; }
    }
}
