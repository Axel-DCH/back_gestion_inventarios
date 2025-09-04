using FABESAN.Inventario.Core.DTOs;

namespace FABESAN.Inventario.Core.InterfacesServices
{
    public interface ITipoGradoService
    {
        Task<bool> delete(int id);
        Task<IEnumerable<TipoGradoDTO>> getAll();
        Task<TipoGradoDTO?> getById(int id);
        Task<bool> post(TipoGradoPostDTO tipoGradoDTO);
        Task<bool> update(TipoGradoDTO tipoGradoDTO);
    }
}