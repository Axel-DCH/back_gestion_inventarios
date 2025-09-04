using FABESAN.Inventario.Core.DTOs;
using FABESAN.Inventario.Core.Entities;

namespace FABESAN.Inventario.Core.Interfaces
{
	public interface ISolicitudActualizacionRepository
	{
		Task<bool> Delete(int id);
		Task<IEnumerable<SolicitudActualizacion>> GetSolicitudActualizacion();
		Task<SolicitudActualizacion> GetSolicitudActualizacionById(int id);
		Task<int?> InsertSolicitudActualizacion(SolicitudActualizacion solicitudActualizacion);
		Task<bool> Update(SolicitudActualizacion solicitudActaualizacion);
        Task<IEnumerable<ActualizacionSQLDetalle>> GetDetalleActualizacion();

    }
}