using FABESAN.Inventario.Core.DTOs;

namespace FABESAN.Inventario.Core.Interfaces
{
    public interface IUsuarioService
    {
        Task<bool> delete(int id);
        Task<IEnumerable<UsuarioDTO>> getAll();
        Task<UsuarioDTO?> getById(int id);
        Task<bool> post(UPostDTO postdto);
        Task<bool> Register(UsuarioAuthRequestDTO usuarioAuthRequestDTO);
        Task<bool> update(UUpdateDTO updateDTO);
        Task<UsuarioAuthResponseDTO> Validate(string email, string password);
        Task<IEnumerable<UsuarioNombDTO>> getNomb();
        Task<IEnumerable<UsuarioChangePasswordDTO>> GetUsuarioPass();
        Task<bool> UpdatePassword(UUpdatePasswordDTO uUpdatePasswordDTO);
    }
}