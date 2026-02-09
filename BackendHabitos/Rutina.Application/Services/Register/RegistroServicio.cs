using Rutina.Application.DTOs.Register;
using Rutina.Application.Interfaces;
using Rutina.Domain.Entities;
using BCrypt.Net;

namespace Rutina.Application.Services.Register
{
    public class RegistroServicio
    {
        private readonly IUsuarioRepositorio _usuarioRepositorio;

        public RegistroServicio(IUsuarioRepositorio usuarioRepositorio)
        {
            _usuarioRepositorio = usuarioRepositorio;
        }

        public async Task Registrar(RegistroUsuarioDTO parametros)
        {
            var nuevoUsuario = new Usuario
            {
                Nombre = parametros.Nombre,
                CorreoElectronico = parametros.CorreoElectronico,
                ContrasenaHash = BCrypt.Net.BCrypt.HashPassword(parametros.Contrasena),
                FechaRegistro = DateTime.UtcNow,
                Activo = true
            };

            await _usuarioRepositorio.CrearUsuarioAsync(nuevoUsuario);
        }
    }
}