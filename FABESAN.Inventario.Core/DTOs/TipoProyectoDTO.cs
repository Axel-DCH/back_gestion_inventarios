using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FABESAN.Inventario.Core.DTOs
{
	public class TipoProyectoDTO
	{
		public int TipoProyectoId { get; set; }

		public string? TpDescripcion { get; set; }
	}

	public class TipoProyectoPostDTO
	{
		public string? TpDescripcion { get; set; }
	}
}

