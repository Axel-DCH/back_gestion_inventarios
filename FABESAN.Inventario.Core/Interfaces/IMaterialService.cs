using FABESAN.Inventario.Core.DTOs;

namespace FABESAN.Inventario.Core.Interfaces
{
    public interface IMaterialService
    {
        Task<bool> Delete(int id);
        Task<IEnumerable<MaterialDTO>> GetAll();
        Task<IEnumerable<MaterialFullDTO>> GetAllFull();
        Task<MaterialDTO> GetById(int id);
        Task<int?> Insert(MaterialInsertDTO materialInsertDTO);
        Task<bool> Update(MaterialDTO materialDTO);
        Task<IEnumerable<MaterialSQLDTO>> GetDetallesSQL();
        Task<bool> UpdateCant(MaterialUpdateCantDTO materialUpdateCantDTO);
        Task<bool> UpdateSalida(MaterialUpdateSalidaDTO materialUpdateSalidaDTO);
    }
}