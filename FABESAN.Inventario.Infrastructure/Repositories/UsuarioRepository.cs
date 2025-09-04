using FABESAN.Inventario.Core.Entities;
using FABESAN.Inventario.Core.Interfaces;
using FABESAN.Inventario.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FABESAN.Inventario.Infrastructure.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly FabLabInventarioContext _context;

        public UsuarioRepository(FabLabInventarioContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Usuario>> GetUsuarios()
        {
            var search = await _context.Usuario
                .OrderByDescending(u => u.FechaActualizacion)
                .ToListAsync();

            return (search.Any()) ? search : Enumerable.Empty<Usuario>();
        }

            public async Task<Usuario?> GetUsuarioById(int id)
        {
            var search = await _context.Usuario.FindAsync(id);
            return (search != null) ? search : null;
        }

        public async Task<bool> insert(Usuario u)
        {
            await _context.Usuario.AddAsync(u);
            int rows = await _context.SaveChangesAsync();
            return rows > 0;
        }

        public async Task<bool> update(Usuario u)
        {
            _context.Update(u);
            int rows = await _context.SaveChangesAsync();
            return rows > 0;
        }

        public async Task<bool> delete(int id)
        {
            var search = await _context.Usuario.FindAsync(id);
            if (search != null)
            {
                _context.Usuario.Remove(search);
                int rows = await _context.SaveChangesAsync();
                return rows > 0;
            }
            else { return false; }
        }

        public async Task<Usuario> SigIn(string email, string contraseña)
        {
            var user = await _context
                .Usuario
                .Where(x => x.UCorreo == email && x.UContraseña == contraseña && x.UEstado == true).FirstOrDefaultAsync();
            if (user == null)
            {
                return null;
            }
            return user;
        }
        public async Task<bool> SignUp(Usuario user)
        {
            await _context.Usuario.AddAsync(user);
            int rows = await _context.SaveChangesAsync();
            return rows > 0;
        }

        public async Task<bool> IsEmailRegistered(string email)
        {
            return await _context.Usuario.Where(x => x.UCorreo == email).AnyAsync();

        }
    }
}
