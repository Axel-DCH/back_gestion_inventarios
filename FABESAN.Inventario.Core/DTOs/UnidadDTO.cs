using FABESAN.Inventario.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FABESAN.Inventario.Core.DTOs
{
    public class UnidadDTO
    {
        public int UnidadId { get; set; }

        public string? DescripcionUnidad { get; set; }
    }

    public class InsertUnidadDTO
    {
        public string? DescripcionUnidad { get; set; }
    }
}
