using FABESAN.Inventario.Core.Entities;

namespace FABESAN.Inventario.Core.Interfaces
{
	public interface ITipoGradoRepository
	{
		Task<bool> delete(int id);
		Task<IEnumerable<TipoGrado>> getAll();
		Task<TipoGrado?> getById(int id);
		Task<bool> postTipoGrado(TipoGrado tipo);
		Task<bool> update(TipoGrado tipo);
	}
}