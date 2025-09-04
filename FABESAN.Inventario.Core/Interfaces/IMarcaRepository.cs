using FABESAN.Inventario.Core.Entities;

namespace FABESAN.Inventario.Core.Interfaces
{
    public interface IMarcaRepository
    {
        Task<bool> Delete(int id);
        Task<IEnumerable<Marca>> GetAll();
        Task<Marca> GetById(int id);
        Task<bool> Insert(Marca marca);
        Task<bool> Update(Marca marca);
    }
}