using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Rutina.Application.DTOs.Frequency;
using Rutina.Application.Services.Frequency;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Rutina.Api.Controllers.FrequencyController
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [Tags("Frecuencia")]
    public class FrecuenciaControlador : ControllerBase
    {
        private readonly FrecuenciaServicio _frecuenciaServicio;

        public FrecuenciaControlador(FrecuenciaServicio frecuenciaServicio)
        {
            _frecuenciaServicio = frecuenciaServicio;
        }

        [HttpGet("ListarFrecuencias")]
        public async Task<ActionResult<List<FrecuenciaDTO>>> ListarFrecuencias()
        {
            try
            {
                var frecuencias = await _frecuenciaServicio.ListarFrecuenciaAsync();
                return Ok(frecuencias);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error interno al obtener las frecuencias." });
            }
        }

        [HttpGet("ObtenerFrecuenciaPorId/{idFrecuencia}")]
        public async Task<ActionResult<FrecuenciaDTO>> ObtenerFrecuenciaPorId(int idFrecuencia)
        {
            try
            {
                var frecuencia = await _frecuenciaServicio.ObtenerFrecuenciaPorIdAsync(idFrecuencia);
                if (frecuencia == null) return NotFound(new { mensaje = "Frecuencia no encontrada." });

                return Ok(frecuencia);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error interno al buscar la frecuencia." });
            }
        }

        [HttpPost("CrearFrecuencia")]
        public async Task<IActionResult> CrearFrecuencia([FromBody] FrecuenciaDTO dto)
        {
            try
            {
                var idNuevaFrecuencia = await _frecuenciaServicio.CrearFrecuenciaAsync(dto);
                return CreatedAtAction(nameof(ObtenerFrecuenciaPorId), new { id = idNuevaFrecuencia }, new { id = idNuevaFrecuencia, mensaje = "Frecuencia creada con éxito" });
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
                return StatusCode(500, new { mensaje = "Ocurrió un error interno al crear la frecuencia." });
            }
        }

        [HttpPut("ActualizarFrecuencia/{idFrecuencia}")]
        public async Task<IActionResult> ActualizarFrecuencia(int idFrecuencia, [FromBody] FrecuenciaDTO dto)
        {
            try
            {
                await _frecuenciaServicio.ActualizarFrecuenciaAsync(idFrecuencia, dto);
                return Ok(new { success = true, mensaje = "Frecuencia actualizada correctamente." });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensaje = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error interno al actualizar." });
            }
        }

        [HttpDelete("EliminarFrecuencia/{idFrecuencia}")]
        public async Task<IActionResult> EliminarFrecuencia(int idFrecuencia)
        {
            try
            {
                await _frecuenciaServicio.EliminarFrecuenciaAsync(idFrecuencia);
                return Ok(new { success = true, mensaje = "Frecuencia eliminada correctamente." });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error interno al eliminar." });
            }
        }

    }
}
