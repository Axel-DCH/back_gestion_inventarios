using FABESAN.Inventario.Core.Entities;

namespace FABESAN.Inventario.Core.Interfaces
{
    public interface ISolicitudEntradaRepository
    {
        Task<bool> delete(int id);
        Task<IEnumerable<SolicitudEntrada>> getAll();
        Task<IEnumerable<SolicitudEntrada>> GetAllFechaRec();
        Task<SolicitudEntrada?> getById(int id);
        Task<int?> insert(SolicitudEntrada se);
        Task<bool> update(SolicitudEntrada se);
    }
}