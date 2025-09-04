using FABESAN.Inventario.Core.Entities;

namespace FABESAN.Inventario.Core.Interfaces
{
    public interface ICategoriaRepository
    {
        Task<bool> Delete(int id);
        Task<IEnumerable<Categoria>> GetAll();
        Task<Categoria> GetById(int id);
        Task<bool> Insert(Categoria categoria);
        Task<bool> Update(Categoria categoria);
    }
}