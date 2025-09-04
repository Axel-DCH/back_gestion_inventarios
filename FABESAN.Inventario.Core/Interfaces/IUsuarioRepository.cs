using FABESAN.Inventario.Core.DTOs;
using FABESAN.Inventario.Core.Entities;

namespace FABESAN.Inventario.Core.Interfaces
{
    public interface IUsuarioRepository
    {
        Task<bool> delete(int id);
        Task<Usuario?> GetUsuarioById(int id);
        Task<IEnumerable<Usuario>> GetUsuarios();
        Task<bool> insert(Usuario u);
        Task<bool> IsEmailRegistered(string email);
        Task<Usuario> SigIn(string email, string contraseña);
        Task<bool> SignUp(Usuario user);
        Task<bool> update(Usuario u);
    }
}