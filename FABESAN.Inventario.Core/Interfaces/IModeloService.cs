using FABESAN.Inventario.Core.DTOs;

namespace FABESAN.Inventario.Core.Interfaces
{
    public interface IModeloService
    {
        Task<bool> Delete(int id);
        Task<IEnumerable<ModeloDTO>> GetAll();
        Task<ModeloDTO> GetById(int id);
        Task<bool> Insert(ModeloInsertDTO modeloInsertDTO);
        Task<bool> Update(ModeloDTO modeloDTO);
    }
}