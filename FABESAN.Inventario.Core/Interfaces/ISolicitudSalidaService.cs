using FABESAN.Inventario.Core.DTOs;

namespace FABESAN.Inventario.Core.InterfacesServices
{
    public interface ISolicitudSalidaService
    {
        Task<bool> delete(int id);
        Task<IEnumerable<SolicitudSalidaDTO>> getAll();
        Task<SolicitudSalidaDTO?> getById(int id);
        Task<int?> post(SolicitudSalidaPostDTO solicitudSalidaPostDTO);
        Task<bool> update(SolicitudSalidaDTO solicitudSalidaDTO);
        Task<IEnumerable<SalidaSQLDetalleDTO>> getAllSqlDetalle();
        Task<bool> updateStock(UpdateSalidaEstDTO updateSalidaEstDTO);
        Task<IEnumerable<ListDevolucionDTO>> getListDev();
        Task<SalidaSQLDetalleDTO> GetDevo(int id);
        Task<IEnumerable<SalidaSQLDetalleDTO>> getAllSqlDetalleUserNormal(int id);


     }
}