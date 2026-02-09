using Rutina.Application.DTOs.Register;
using Rutina.Application.Interfaces;
using Rutina.Domain.Entities;
using Rutina.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rutina.Infrastructure.Repositories
{
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        private readonly HabitoUsuarioContext _context;

        public UsuarioRepositorio(HabitoUsuarioContext context)
        {
            _context = context;
        }

        public async Task<int> CrearUsuarioAsync(Usuario usuario)
        {
            if (usuario == null) throw new ArgumentNullException(nameof(usuario));

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            return usuario.IdUsuario;
        }
    }
}
 