using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Rutina.Application.DTOs.Habit;
using Rutina.Application.Services.Habit;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Rutina.Api.Controllers.HabitController
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [Tags("Hábito")]
    public class HabitoControlador : ControllerBase
    {
        private readonly HabitoServicio _habitoServicio;
        public HabitoControlador(HabitoServicio habitoServicio)
        {
            _habitoServicio = habitoServicio;
        }

        [HttpGet("ListarHabitos")]
        public async Task<ActionResult<List<HabitoDetalleDTO>>> ListarHabitos()
        {
            try
            {
                int idUsuario = ObtenerUsuarioIdSesion();
                var habitos = await _habitoServicio.ObtenerHabitosPorUsuario(idUsuario);
                return Ok(habitos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener los hábitos." });
            }
        }

        [HttpGet("ObtenerHabitoPorId/{id}")]
        public async Task<ActionResult<HabitoDetalleDTO>> ObtenerPorId(int id)
        {
            try
            {
                int idUsuario = ObtenerUsuarioIdSesion();
                var habito = await _habitoServicio.ObtenerHabitoPorIdAsync(id, idUsuario);

                if (habito == null)
                {
                    return NotFound(new { mensaje = "El hábito no existe o no te pertenece." });
                }

                return Ok(habito);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error interno al buscar el hábito." });
            }
        }

        [HttpPost("CrearHabito")]
        public async Task<IActionResult> CrearHabito([FromBody] HabitoDetalleDTO dto)
        {
            try
            {
                int idUsuario = ObtenerUsuarioIdSesion();
                var idNuevoHabito = await _habitoServicio.crearHabitoAsync(dto, idUsuario);
                return CreatedAtAction(nameof(ListarHabitos), new { id = idNuevoHabito }, new { id = idNuevoHabito, mensaje = "Hábito creado con éxito" });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Ocurrió un error interno al crear el hábito." });
            }
        }

        [HttpPut("ActualizarHabito")]
        public async Task<IActionResult> ActualizarHabito([FromBody] HabitoDetalleDTO dto)
        {
            try
            {
                int idUsuario = ObtenerUsuarioIdSesion();
                await _habitoServicio.ActualizarHabitoAsync(dto, idUsuario);
                return Ok(new { success = true, mensaje = "Hábito actualizado correctamente." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error interno al actualizar." });
            }
        }

        [HttpDelete("EliminarHabito/{idHabito}")]
        public async Task<IActionResult> Eliminar(int idHabito)
        {
            try
            {
                int idUsuario = ObtenerUsuarioIdSesion();
                await _habitoServicio.EliminarHabitoAsync(idHabito, idUsuario);
                return Ok(new { success = true, mensaje = "Hábito eliminado (archivado) correctamente." });
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error interno al eliminar." });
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
            throw new UnauthorizedAccessException("Usuario no identificado en el token.");
        }

    }
}
