using FABESAN.Inventario.Core.Entities;

namespace FABESAN.Inventario.Core.Interfaces
{
	public interface ITipoProyectoRepository
	{
		Task<bool> delete(int id);
		Task<IEnumerable<TipoProyecto>> getAll();
		Task<TipoProyecto?> getById(int id);
		Task<bool> postTipoProyecto(TipoProyecto tipo);
		Task<bool> update(TipoProyecto tipo);
	}
}