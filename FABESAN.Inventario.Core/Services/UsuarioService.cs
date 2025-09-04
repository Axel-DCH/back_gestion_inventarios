using FABESAN.Inventario.Core.DTOs;
using FABESAN.Inventario.Core.Entities;
using FABESAN.Inventario.Core.Interfaces;
using FABESAN.Inventario.Core.InterfacesServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Mail;
using System.Net;

namespace FABESAN.Inventario.Core.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;

        public UsuarioService(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        public async Task<UsuarioDTO?> getById(int id)
        {
            var search = await _usuarioRepository.GetUsuarioById(id);
            return (search != null) ? new UsuarioDTO
            {
                UsuarioId = search.UsuarioId,
                TipoUsuarioId = search.TipoUsuarioId,
                TipoGradoId = search.TipoGradoId,
                UNombre = search.UNombre,
                UApellido = search.UApellido,
                UCodigo = search.UContraseña,
                UCorreo = search.UCorreo,
                UEstado = search.UEstado,
                FechaRegistro = search.FechaRegistro,
                FechaActualizacion = search.FechaActualizacion,
            } : null;
        }

        public async Task<IEnumerable<UsuarioDTO>> getAll()
        {
            var search = await _usuarioRepository.GetUsuarios();
            return (search.Any()) ? search.Select(x => new UsuarioDTO
            {
                UsuarioId = x.UsuarioId,
                TipoUsuarioId = x.TipoUsuarioId,
                TipoGradoId = x.TipoGradoId,
                UNombre = x.UNombre,
                UApellido = x.UApellido,
                UCodigo = x.UContraseña,
                UCorreo = x.UCorreo,
                UEstado = x.UEstado,
                FechaRegistro = x.FechaRegistro,
                FechaActualizacion = x.FechaActualizacion,
            }) : Enumerable.Empty<UsuarioDTO>();
        }

        public async Task<IEnumerable<UsuarioNombDTO>> getNomb()
        {
            var search = await _usuarioRepository.GetUsuarios();
            return (search.Any()) ? search.Select(x => new UsuarioNombDTO{
                UsuarioId= x.UsuarioId,
                TipoUsuarioId = x.TipoUsuarioId,
                TipoGradoId = x.TipoGradoId,
                UNombre = x.UNombre,
                UApellido = x.UApellido,
            }) : Enumerable.Empty<UsuarioNombDTO>();
        }

        public async Task<IEnumerable<UsuarioChangePasswordDTO>> GetUsuarioPass()
        {
            var search = await _usuarioRepository.GetUsuarios();
            return (search.Any()) ? search.Select(x => new UsuarioChangePasswordDTO
            {
                UsuarioId = x.UsuarioId,
                UNombre = x.UNombre,
                UApellido = x.UApellido,
                FechaActualizacion = x.FechaActualizacion,
                FechaRegistro = x.FechaRegistro,
                UCorreo = x.UCorreo,
                UEstado = x.UEstado,
            }) : Enumerable.Empty<UsuarioChangePasswordDTO>();
        }

        public async Task<bool> post(UPostDTO postdto)
        {
            return await _usuarioRepository.insert(new Usuario
            {
                TipoUsuarioId = postdto.TipoUsuarioId,
                TipoGradoId = postdto.TipoGradoId,
                UNombre = postdto.UNombre,
                UApellido = postdto.UApellido,
                UContraseña = postdto.UCodigo,
                UCorreo = postdto.UCorreo,
                UEstado = postdto.UEstado,
                FechaRegistro = DateTime.Now,
                FechaActualizacion = DateTime.Now,
            });
        }

        public async Task<bool> update(UUpdateDTO updateDTO)
        {
            var capture = await _usuarioRepository.GetUsuarioById(updateDTO.UsuarioId);
            capture.TipoUsuarioId = updateDTO.TipoUsuarioId;
            capture.TipoGradoId = updateDTO.TipoGradoId;
            capture.UNombre = updateDTO.UNombre;
            capture.UApellido = updateDTO.UApellido;
            capture.UContraseña = updateDTO.UCodigo;
            capture.UCorreo = updateDTO.UCorreo;
            capture.UEstado = updateDTO.UEstado;
            capture.FechaActualizacion = DateTime.Now;

            return await _usuarioRepository.update(capture);
        }


        public async Task<bool> UpdatePassword(UUpdatePasswordDTO uUpdatePasswordDTO)
        {
            var usuario = await _usuarioRepository.GetUsuarioById(uUpdatePasswordDTO.UsuarioId);
            if (usuario == null)
            {
                // Manejar el caso cuando el usuario no es encontrado
                return false;
            }

            usuario.UContraseña = uUpdatePasswordDTO.UCodigo;
            usuario.FechaActualizacion = DateTime.Now;

            bool updateResult = await _usuarioRepository.update(usuario);
            return updateResult;
        }

        public async Task<bool> delete(int id)
        {
            return await _usuarioRepository.delete(id);
        }

        public async Task<UsuarioAuthResponseDTO> Validate(string email, string password)
        {
            var user = await _usuarioRepository.SigIn(email, password);
            if (user == null)
            {
                return null;
            }

            var userDTO = new UsuarioAuthResponseDTO()
            {
                UsuarioId = user.UsuarioId,
                TipoUsuarioId = user.TipoUsuarioId,
                TipoGradoId = user.TipoGradoId,
                UNombre = user.UNombre,
                UApellido = user.UApellido,
                UCorreo = user.UCorreo,
                UEstado = user.UEstado,
                FechaRegistro = user.FechaRegistro,
                FechaActualizacion = user.FechaActualizacion,
            };
            return userDTO;
        }

        public async Task<bool> Register(UsuarioAuthRequestDTO usuarioAuthRequestDTO)
        {
            //Validacion para registro
            var emailResult = await _usuarioRepository.IsEmailRegistered(usuarioAuthRequestDTO.UCorreo);
            if (emailResult)
            {
                return false;
            }
            var user = new Usuario()
            {
                TipoUsuarioId = usuarioAuthRequestDTO.TipoUsuarioId,
                TipoGradoId = usuarioAuthRequestDTO.TipoGradoId,
                UNombre = usuarioAuthRequestDTO.UNombre,
                UApellido = usuarioAuthRequestDTO.UApellido,
                UContraseña = usuarioAuthRequestDTO.UContraseña,
                UCorreo = usuarioAuthRequestDTO.UCorreo,
                UEstado = true,
                FechaRegistro = DateTime.Now,
                FechaActualizacion = DateTime.Now,
            };
            var result = await _usuarioRepository.SignUp(user);
            return result;
        }
    }
}
