using Microsoft.AspNetCore.Mvc;
using Rutina.Application.DTOs.Register;
using Rutina.Application.Services.Register;

namespace Rutina.Api.Controllers.UsuarioController
{
    [ApiController]
    [Route("api/Usuario")]
    [Tags("Usuario")]
    public class UsuarioControlador : ControllerBase
    {
        private readonly RegistroServicio _registroServicio;

        public UsuarioControlador(RegistroServicio registroServicio)
        {
            _registroServicio = registroServicio;
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar([FromBody] RegistroUsuarioDTO parametros)
        {
            if (parametros == null) return BadRequest("Los datos son obligatorios.");

            try
            {
                await _registroServicio.Registrar(parametros);
                return Ok(new { mensaje = "Usuario creado exitosamente" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}
