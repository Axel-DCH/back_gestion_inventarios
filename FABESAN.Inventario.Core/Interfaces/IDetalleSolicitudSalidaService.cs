using FABESAN.Inventario.Core.DTOs;

namespace FABESAN.Inventario.Core.InterfacesServices
{
    public interface IDetalleSolicitudSalidaService
    {
        Task<bool> delete(int id);
        Task<IEnumerable<DetalleSolicitudSalidaDTO>> getAll();
        Task<DetalleSolicitudSalidaDTO?> getById(int id);
        Task<bool> post(DetalleSolicitudSalidaPostDTO detalleSolicitudSalidaPostDTO);
        Task<bool> update(DetalleSolicitudSalidaDTO detalleSolicitudSalidaDTO);
        Task<IEnumerable<DetalleSolicitudSalidaSQLDTO>> GetDetalleSolicitudSalidaByIdAsync(int solicitudSalidaId);
        Task<IEnumerable<DetalleSalidaSQLBasicDTO>> GetDetallesListMat(int solicitudSalidaId);
    }
}