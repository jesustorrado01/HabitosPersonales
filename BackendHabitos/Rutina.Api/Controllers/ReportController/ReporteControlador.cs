using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Rutina.Application.Services.Report;

namespace Rutina.Api.Controllers.ReportController
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [Tags("Reportes")]
    public class ReporteControlador : ControllerBase
    {
        private readonly ReporteServicio _reporteServicio;

        public ReporteControlador(ReporteServicio reporteServicio)
        {
            _reporteServicio = reporteServicio;
        }

        [HttpGet("resumenMensual")]
        public async Task<IActionResult> ObtenerResumenMensual()
        {
            try
            {
                int idUsuario = ObtenerUsuarioIdSesion();
                var resultado = await _reporteServicio.ObtenerMetricas30Dias(idUsuario);
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al generar reporte" });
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
