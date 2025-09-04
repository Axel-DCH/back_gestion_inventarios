using FABESAN.Inventario.Core.DTOs;

namespace FABESAN.Inventario.Core.Interfaces
{
    public interface ICategoriaService
    {
        Task<bool> Delete(int id);
        Task<IEnumerable<CategoriaDTO>> GetAll();
        Task<CategoriaDTO> GetById(int id);
        Task<bool> Insert(CategoriaInsertDTO categoriaInsertDTO);
        Task<bool> Update(CategoriaDTO categoriaDTO);
    }
}