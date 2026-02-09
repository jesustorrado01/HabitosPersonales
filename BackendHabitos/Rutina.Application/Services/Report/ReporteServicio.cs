using Rutina.Application.DTOs.Report;
using Rutina.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rutina.Application.Services.Report
{
    public class ReporteServicio
    {
        private readonly IReporteRepositorio _reporteRepositorio;

        public ReporteServicio(IReporteRepositorio reporteRepositorio)
        {
            _reporteRepositorio = reporteRepositorio;
        }

        public async Task<List<ReporteDTO>> ObtenerMetricas30Dias(int idUsuario)
        {
            var fechaFin = DateOnly.FromDateTime(DateTime.Today);
            var fechaInicio = fechaFin.AddDays(-30);

            return await _reporteRepositorio.ObtenerResumenDiarioAsync(idUsuario, fechaInicio, fechaFin);
        }

        public async Task<List<ReporteDTO>> ObtenerMetricasPorRango(int idUsuario, DateTime inicio, DateTime fin)
        {
            if (inicio > fin) throw new ArgumentException("La fecha de inicio no puede ser mayor a la fecha fin.");

            return await _reporteRepositorio.ObtenerResumenDiarioAsync(
                idUsuario, 
                DateOnly.FromDateTime(inicio), 
                DateOnly.FromDateTime(fin)
            );
        }
    }
}
