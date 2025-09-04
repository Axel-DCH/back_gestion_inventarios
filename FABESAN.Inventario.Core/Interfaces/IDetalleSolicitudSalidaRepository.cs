using FABESAN.Inventario.Core.DTOs;
using FABESAN.Inventario.Core.Entities;

namespace FABESAN.Inventario.Core.Interfaces
{
	public interface IDetalleSolicitudSalidaRepository
	{
		Task<bool> delete(int id);
		Task<IEnumerable<DetalleSolicitudSalida>> getAll();
		Task<DetalleSolicitudSalida?> getById(int id);
		Task<bool> postDetalleSolicitudSalida(DetalleSolicitudSalida d);
		Task<bool> update(DetalleSolicitudSalida d);
        Task<IEnumerable<DetalleSolicitudSalidaSQL>> GetDetalleSolicitudSalidaByIdAsync(int solicitudSalidaId);
		Task<IEnumerable<DetalleSalidaSQLBasic>> GetDetallesSalida(int solicitudSalidaID);
    }
}