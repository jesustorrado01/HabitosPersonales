using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Rutina.Infrastructure.Data;
using Rutina.Application.DTOs.Login;

namespace Rutina.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly HabitoUsuarioContext _context;

        public LoginController(IConfiguration config, HabitoUsuarioContext context)
        {
            _config = config;
            _context = context;
        }

        [HttpPost("Auth")]
        public async Task<IActionResult> Login([FromBody] LoginRequisitoDTO parametros)
        {
            var usuarioDb = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Nombre == parametros.Identificador || u.CorreoElectronico == parametros.Identificador);

            if (usuarioDb == null || usuarioDb.ContrasenaHash != parametros.Contrasena)
            {
                return Unauthorized(new { mensaje = "Credenciales inválidas" });
            }

            var tokenHandler = new JwtSecurityTokenHandler();
            var secretKey = _config["Jwt:Key"] ?? "ClaveSuperSecretaDeAlMenos32CaracteresDeLargo";
            var key = Encoding.ASCII.GetBytes(secretKey);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, usuarioDb.IdUsuario.ToString()),
                    new Claim(ClaimTypes.Name, usuarioDb.Nombre),
                    new Claim(ClaimTypes.Email, usuarioDb.CorreoElectronico ?? "")
                }),
                Expires = DateTime.UtcNow.AddHours(8),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
                Issuer = _config["Jwt:Issuer"],
                Audience = _config["Jwt:Audience"]
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(token);

            return Ok(new
            {
                Token = tokenString,
                Usuario = usuarioDb.Nombre,
                Expiracion = tokenDescriptor.Expires
            });
        }
    }
}