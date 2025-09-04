using FABESAN.Inventario.Core.Entities;

namespace FABESAN.Inventario.Core.Interfaces
{
	public interface ISolicitudSalidaRepository
	{
		Task<bool> delete(int id);
		Task<IEnumerable<SolicitudSalida>> getAll();
		Task<SolicitudSalida?> getById(int id);
		Task<int?> postDetalleSolicitudSalida(SolicitudSalida d);
        Task<bool> update(SolicitudSalida d);
		Task<IEnumerable<SalidaSQLDetalle>> GetDetalleSalida();
		Task<IEnumerable<int>> ObtenerIdsDeSolicitudesDeSalidaDistintos();
		Task<SalidaSQLDetalle> GetDetalleDevol(int id);
		Task<IEnumerable<SalidaSQLDetalle>> GetDetalleSalidaUserNormal(int id);

    }
}