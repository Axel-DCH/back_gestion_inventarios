using FABESAN.Inventario.Core.DTOs;
using FABESAN.Inventario.Core.Entities;
using FABESAN.Inventario.Core.Interfaces;
using FABESAN.Inventario.Core.InterfacesServices;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mail;
using System.Net;
using FABESAN.Inventario.Infrastructure.Repositories;

namespace FABESAN.Inventario.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioService _service;

        public UsuarioController(IUsuarioService service)
        {
            _service = service;
        }

        [HttpPost("SignIn")]
        public async Task<IActionResult> SignIn([FromBody] UsuarioAuthenticationDTO usuarioAuthenticationDTO)
        {
            var result = await _service.Validate(usuarioAuthenticationDTO.UCorreo, usuarioAuthenticationDTO.UContraseña);
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }

        [HttpPost("SignUp")]
        public async Task<IActionResult> SignUp(UsuarioAuthRequestDTO usuarioAuthRequestDTO)
        {
            var result = await _service.Register(usuarioAuthRequestDTO);
            if (!result)
            {
                return BadRequest();
            }
            return Ok(result);
        }




        [HttpGet("{id}")]
        public async Task<IActionResult> GetUsuarioById(int id)
        {
            var search = await _service.getById(id);
            return (search != null) ? Ok(search) : NotFound("Tipo de usuario no encontrado");
        }

        [HttpGet]
        public async Task<IActionResult> GetUsuarios()
        {
            var search = await _service.getAll();
            return Ok(search);
        }

        [HttpGet("nomb")]
        public async Task<IActionResult> GetNomb()
        {
            var search = await _service.getNomb();
            return Ok(search);
        }

        [HttpGet("ChangePass")]
        public async Task<IActionResult> GetUsuarioChange()
        {
            var search = await _service.GetUsuarioPass();
            return Ok(search);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUsuario(UPostDTO postdto)
        {
            // Primero se envía el registo
            var search = await _service.post(postdto);

            // Se llama el ultimo elemento registrado(el nuestro)
            // var lista = await _service.getAll();

            // se inicia el protocolo de envío de mensaje
            // string fromMail = "compugrafica56@gmail.com";
            // string fromPassword = "mhsaihtkcohzxcjw";

            // MailMessage message = new MailMessage();
            // message.From = new MailAddress(fromMail);
            // message.Subject = "Test Subject";
            // message.To.Add(new MailAddress(lista.Last().UCorreo));
            // message.Body = "<html><Body> Test Body. </body></html>";
            // message.IsBodyHtml = true;

            // var smtpClient = new SmtpClient("smtp.gmail.com")
            // {
            //    Port = 587,
            //    Credentials = new NetworkCredential(fromMail, fromPassword),
            //   EnableSsl = true,
            // };
            // smtpClient.Send(message);

            // Se retorna los valores necesarios finalizada la operación
            return (search) ? Ok(search) : BadRequest("Error al crear el usuario");
        }

        [HttpPut]
        public async Task<IActionResult> updateTipoUsuario(UUpdateDTO updateDTO)
        {
            bool update = await _service.update(updateDTO);
            return Ok(update);
        }

        [HttpPut("password")]
        public async Task<IActionResult> updatePassword(UUpdatePasswordDTO uUpdatePasswordDTO)
        {
            bool update = await _service.UpdatePassword(uUpdatePasswordDTO);
            if (update == true)
            {
                var usuario = await _service.getById(uUpdatePasswordDTO.UsuarioId);
                await SendPasswordUpdateEmail(usuario.UCorreo, uUpdatePasswordDTO.UCodigo);
                return Ok(update);
            }
            return BadRequest("Error al actualizar contraseña");
        }

        private async Task SendPasswordUpdateEmail(string toEmail, string newPassword)
        {
            string fromEmail = "sebastianpuruguay15@gmail.com";
            string smtpPassword = "pdnqflopjpmgdgsj";
            string smtpHost = "smtp.gmail.com";
            int smtpPort = 587;

            using (var smtpClient = new SmtpClient(smtpHost)
            {
                Port = smtpPort,
                Credentials = new NetworkCredential(fromEmail, smtpPassword),
                EnableSsl = true,
            })
            {
                var mailMessage = new MailMessage
                {
                    From = new MailAddress(fromEmail),
                    Subject = "Actualización de contraseña",
                    Body = $"Su contraseña ha sido actualizada exitosamente: {newPassword}",
                    IsBodyHtml = false,
                };
                mailMessage.To.Add(toEmail);

                try
                {
                    await smtpClient.SendMailAsync(mailMessage);
                }
                catch (Exception ex)
                {
                    // Manejar la excepción (ej. registrar el error, reintentar, etc.)
                    Console.WriteLine($"Error al enviar el correo electrónico: {ex.Message}");
                }
            }
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteTipoUsuario(int id)
        {
            var result = await _service.delete(id);
            return (result) ? Ok(result) : BadRequest("Error al eliminar el tipo de usuario");
        }
    }
}
