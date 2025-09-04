using FABESAN.Inventario.Core.DTOs;

namespace FABESAN.Inventario.Core.InterfacesServices
{
    public interface ISolicitudActualizacionService
    {
        Task<bool> Delete(int id);
        Task<IEnumerable<SolicitudActualizacionDTO>> GetSolicitudActualizacion();
        Task<SolicitudActualizacionDTO?> GetSolicitudActualizacionById(int id);
        Task<int?> InsertSolicitudActualizacion(SolicitudActualizacionPostDTO solicitudActualizacion);
        Task<bool> Update(SolicitudActualizacionDTO solicitudActualizacion);
        Task<IEnumerable<ActualizacionSQLDetalleDTO>> getAllSqlDetalle();

    }
}
