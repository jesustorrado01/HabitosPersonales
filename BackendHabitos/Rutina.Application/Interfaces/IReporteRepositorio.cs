using System;
using System.Collections.Generic;
using System.Linq;
using Rutina.Application.DTOs.Report;
using System.Text;
using System.Threading.Tasks;

namespace Rutina.Application.Interfaces
{
    public interface IReporteRepositorio
    {
        Task<List<ReporteDTO>> ObtenerResumenDiarioAsync(int idUsuario, DateOnly fechaInicio, DateOnly fechaFIn);
    }
}
