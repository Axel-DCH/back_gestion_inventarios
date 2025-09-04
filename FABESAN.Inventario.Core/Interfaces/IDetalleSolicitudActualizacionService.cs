using FABESAN.Inventario.Core.DTOs;

namespace FABESAN.Inventario.Core.InterfacesServices
{
    public interface IDetalleSolicitudActualizacionService
    {
        Task<bool> Delete(int id);
        Task<IEnumerable<DetalleSolicitudActualizacionDTO>> GetDetalleSolicitudActualizacion();
        Task<DetalleSolicitudActualizacionDTO?> GetDetalleSolicitudActualizacionById(int id);
        Task<bool> InsertDetalleSolicitudActualizacion(DetalleSolicitudActualizacionPostDTO detalleSolicitudActualizacionPostDTO);
        Task<bool> Update(DetalleSolicitudActualizacionDTO detalleSolicitudActualizacionDTO);

        Task<IEnumerable<DetalleSolicitudActualizacionSQLDTO>> GetDetalleSolicitudActualizacionByIdAsync(int SolicitudActualizacionId);
    }
}