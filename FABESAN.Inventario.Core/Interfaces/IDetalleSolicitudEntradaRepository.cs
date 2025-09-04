using FABESAN.Inventario.Core.DTOs;
using FABESAN.Inventario.Core.Entities;

namespace FABESAN.Inventario.Core.Interfaces
{
    public interface IDetalleSolicitudEntradaRepository
    {
        Task<bool> delete(int id);
        Task<IEnumerable<DetalleSolicitudEntrada>> getAll();
        Task<DetalleSolicitudEntrada?> getById(int id);
        Task<bool> insert(DetalleSolicitudEntrada dse);
        Task<bool> update(DetalleSolicitudEntrada dse);
        Task<IEnumerable<DetalleSolicitudEntradaSQL>> GetDetalleSolicitudEntradaByIdAsync(int solicitudEntradaId);
    }
}