using FABESAN.Inventario.Core.Entities;

namespace FABESAN.Inventario.Infrastructure.Repositories
{
    public interface IModeloRepository
    {
        Task<bool> Delete(int id);
        Task<IEnumerable<Modelo>> GetAll();
        Task<Modelo> GetById(int id);
        Task<bool> Insert(Modelo modelo);
        Task<bool> Update(Modelo modelo);
    }
}