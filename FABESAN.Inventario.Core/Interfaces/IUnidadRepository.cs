using FABESAN.Inventario.Core.Entities;

namespace FABESAN.Inventario.Core.Interfaces
{
    public interface IUnidadRepository
    {
        Task<bool> Delete(int id);
        Task<IEnumerable<Unidad>> GetAll();
        Task<Unidad> GetById(int id);
        Task<bool> Insert(Unidad unidad);
        Task<bool> Update(Unidad unidad);
    }
}