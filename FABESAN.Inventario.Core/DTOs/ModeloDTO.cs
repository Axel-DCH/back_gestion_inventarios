using FABESAN.Inventario.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FABESAN.Inventario.Core.DTOs
{
    public  class ModeloDTO
    {
        public int ModeloId { get; set; }

        public string? ModeloDescripcion { get; set; }

    }

    public class ModeloInsertDTO
    {
        public string? ModeloDescripcion { get; set; }
    }
}
