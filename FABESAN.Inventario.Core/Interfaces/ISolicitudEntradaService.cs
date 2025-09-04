using FABESAN.Inventario.Core.DTOs;

namespace FABESAN.Inventario.Core.InterfacesServices
{
    public interface ISolicitudEntradaService
    {
        Task<bool> delete(int id);
        Task<IEnumerable<SolicitudEntradaDTO>> getAll();
        Task<IEnumerable<SolicitudEntradaDTO>> GetAllFechaRec();
        Task<SolicitudEntradaDTO?> getById(int id);
        Task<int?> post(SEPostDTO postDTO);
        Task<bool> update(SEUpdateDTO updateDTO);
    }
}