using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Rutina.Application.DTOs.Traceability;
using Rutina.Application.Services.Traceability;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Rutina.Api.Controllers.TraceabilityController
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [Tags("Trazabilidad")]
    public class TrazabilidadControaldor : ControllerBase
    {
        private readonly TrazabilidadServicio _trazabilidadServicio;

        public TrazabilidadControaldor(TrazabilidadServicio trazabilidadServicio)
        {
            _trazabilidadServicio = trazabilidadServicio;
        }

        [HttpPost("marcarHabito")]
        public async Task<IActionResult> MarcarHabito([FromBody] RegistroHabitoDTO dto)
        {
            try
            {
                int idUsuario = ObtenerUsuarioIdSesion();

                var resultado = await _trazabilidadServicio.GestionarCumplimientoHabitoAsync(idUsuario, dto);

                return Ok(new { success = true, mensaje = "Hábito actualizado correctamente" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { success = false, mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, mensaje = "Error interno al procesar el hábito" });
            }
        }

        [HttpPost("registrarDiario")]
        public async Task<IActionResult> RegistrarDiario([FromBody] RegistroDiarioDTO dto)
        {
            try
            {
                dto.IdUsuario = ObtenerUsuarioIdSesion();

                var resultado = await _trazabilidadServicio.RegistrarEstadoAnimoAsync(dto);

                return Ok(new { success = true, mensaje = "Diario actualizado correctamente" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { success = false, mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, mensaje = "Error interno al guardar el diario" });
            }
        }

        [HttpGet("rachas/{idHabito}")]
        public async Task<ActionResult<RachaDTO>> ObtenerRachas(int idHabito)
        {
            try
            {
                int idUsuario = ObtenerUsuarioIdSesion();
                var rachas = await _trazabilidadServicio.ObtenerRachasHabitosAsync(idUsuario, idHabito);
                return Ok(rachas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al calcular las rachas." });
            }
        }

        [HttpGet("miDia")]
        public async Task<ActionResult<DiarioHoyDTO>> ObtenerDiarioHoy()
        {
            try
            {
                int idUsuario = ObtenerUsuarioIdSesion();
                var diario = await _trazabilidadServicio.ObtenerDiarioHoyAsync(idUsuario);

                return Ok(diario);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error interno al consultar el diario." });
            }
        }

        private int ObtenerUsuarioIdSesion()
        {
            var identity = HttpContext.User.Identity as ClaimsIdentity;
            if (identity != null)
            {
                var userClaim = identity.FindFirst(ClaimTypes.NameIdentifier);
                if (userClaim != null && int.TryParse(userClaim.Value, out int id))
                {
                    return id;
                }
            }
            throw new UnauthorizedAccessException("No se pudo identificar al usuario.");
        }
    }
}
