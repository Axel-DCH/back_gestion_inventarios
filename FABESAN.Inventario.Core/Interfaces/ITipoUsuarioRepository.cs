using FABESAN.Inventario.Core.Entities;

namespace FABESAN.Inventario.Core.Interfaces
{
    public interface ITipoUsuarioRepository
    {
        Task<bool> delete(int id);
        Task<IEnumerable<TipoUsuario>> getAll();
        Task<TipoUsuario?> getById(int id);
        Task<bool> register(TipoUsuario tu);
        Task<bool> update(TipoUsuario tu);
    }
}