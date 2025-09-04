using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FABESAN.Inventario.Core.DTOs
{
	public class TipoGradoDTO
	{
		public int TipoGradoId { get; set; }

		public string? TgDescripcion { get; set; }
	}

	public class TipoGradoPostDTO
	{
		public string? TgDescripcion { get; set; }
	}


}
