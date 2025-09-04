using FABESAN.Inventario.Core.Entities;

namespace FABESAN.Inventario.Infrastructure.Repositories
{
    public interface IDetalleSolicitudActualizacionRepository
    {
        Task<bool> Delete(int id);
        Task<IEnumerable<DetalleSolicitudActualizacion>> GetDetalleSolicitudActualizacion();
        Task<DetalleSolicitudActualizacion?> GetDetalleSolicitudActualizacionById(int id);
        Task<bool> InsertDetalleSolicitudActualizacion(DetalleSolicitudActualizacion detalle);
        Task<bool> Update(DetalleSolicitudActualizacion detalle);
        Task<IEnumerable<DetalleSolicitudActualizacionSQL>> GetDetalleSolicitudActualizacionByIdAsync(int solicitudSalidaId);
    }
}