using FABESAN.Inventario.Core.DTOs;

namespace FABESAN.Inventario.Core.Interfaces
{
    public interface IUnidadService
    {
        Task<bool> Delete(int id);
        Task<IEnumerable<UnidadDTO>> GetAll();
        Task<UnidadDTO?> GetById(int id);
        Task<bool> Insert(InsertUnidadDTO insertUnidadDTO);
        Task<bool> Update(UnidadDTO unidadDTO);
        
    }
}