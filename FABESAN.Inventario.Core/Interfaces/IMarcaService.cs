using FABESAN.Inventario.Core.DTOs;

namespace FABESAN.Inventario.Core.Interfaces
{
    public interface IMarcaService
    {
        Task<bool> Delete(int id);
        Task<IEnumerable<MarcaDTO>> GetAll();
        Task<MarcaDTO> GetById(int id);
        Task<bool> Insert(MarcaInsertDTO marcaInsertDTO);
        Task<bool> Update(MarcaDTO marcaDTO);
    }
}