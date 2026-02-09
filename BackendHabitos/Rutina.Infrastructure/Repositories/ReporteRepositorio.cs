using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Rutina.Application.DTOs.Report;
using Rutina.Application.Interfaces;
using Rutina.Infrastructure.Data;

namespace Rutina.Infrastructure.Repositories
{
    public class ReporteRepositorio : IReporteRepositorio
    {

        private readonly HabitoUsuarioContext _context;

        public ReporteRepositorio(HabitoUsuarioContext context)
        {
            _context = context;
        }

        public async Task<List<ReporteDTO>> ObtenerResumenDiarioAsync(int idUsuario, DateOnly fechaInicio, DateOnly fechaFIn)
        {
            return await _context.RegistroDiarios
                .Where(rd => rd.IdUsuario == idUsuario && rd.Fecha >= fechaInicio &&
                        rd.Fecha <= fechaFIn)
                .OrderByDescending(rd => rd.Fecha)
                .Select(rd => new ReporteDTO
                {
                    Etiqueta = rd.Fecha.ToString("dd/MM"),
                    PorcentajeAnimo = rd.Animo ?? 0,
                    TotalCumplidos = rd.RegistroHabitos.Count(rh => rh.Cumplido == true && rh.Activo == true)
                }).ToListAsync();
        }
    }
}
