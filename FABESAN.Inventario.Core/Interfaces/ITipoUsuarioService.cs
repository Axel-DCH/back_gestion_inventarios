using FABESAN.Inventario.Core.DTOs;

namespace FABESAN.Inventario.Core.InterfacesServices
{
    public interface ITipoUsuarioService
    {
        Task<bool> delete(int id);
        Task<IEnumerable<TipoUsuarioDTO>> getAll();
        Task<TipoUsuarioDTO?> getById(int id);
        Task<bool> post(TUPostDTO tupostDTO);
        Task<bool> update(TUUpdateDTO tuupdateDTO);
    }
}