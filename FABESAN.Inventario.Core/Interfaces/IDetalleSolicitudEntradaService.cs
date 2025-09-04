using FABESAN.Inventario.Core.DTOs;

namespace FABESAN.Inventario.Core.InterfacesServices
{
    public interface IDetalleSolicitudEntradaService
    {
        Task<bool> delete(int id);
        Task<IEnumerable<DetalleSolicitudEntradaDTO>> getAll();
        Task<DetalleSolicitudEntradaDTO?> getById(int id);
        Task<bool> post(DSEPostDTO postDTO);
        Task<bool> update(DSEUpdateDTO updateDTO);
        Task<IEnumerable<DetalleSolicitudEntradaDTOSQL>> GetDetalleSolicitudEntradaByIdAsync(int solicitudEntradaId);
    }
}