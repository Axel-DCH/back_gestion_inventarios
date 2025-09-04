using FABESAN.Inventario.Core.DTOs;

namespace FABESAN.Inventario.Core.InterfacesServices
{
    public interface ITipoProyectoService
    {
        Task<bool> delete(int id);
        Task<IEnumerable<TipoProyectoDTO>> getAll();
        Task<TipoProyectoDTO?> getById(int id);
        Task<bool> post(TipoProyectoPostDTO tipoProyectoPostDTO);
        Task<bool> update(TipoProyectoDTO tipoProyectoDTO);
    }
}