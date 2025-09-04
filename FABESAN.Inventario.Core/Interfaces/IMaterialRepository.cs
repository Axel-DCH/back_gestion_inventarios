using FABESAN.Inventario.Core.Entities;

namespace FABESAN.Inventario.Core.Interfaces
{
    public interface IMaterialRepository
    {
        Task<bool> Delete(int id);
        Task<IEnumerable<Material>> GetAllFull();
        Task<IEnumerable<Material>> GetAll();
        Task<Material> GetById(int id);
        Task<int?> Insert(Material material);
        Task<bool> Update(Material material);
        Task<IEnumerable<MaterialSQL>> GetDetalleMaterial();
    }
}