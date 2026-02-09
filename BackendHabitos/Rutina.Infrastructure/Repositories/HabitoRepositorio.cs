using System;
using System.Collections.Generic;
using System.Linq;
using Rutina.Application.Interfaces;
using Rutina.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Rutina.Infrastructure.Data;
using System.Text;
using System.Threading.Tasks;

namespace Rutina.Infrastructure.Repositories
{
    public class HabitoRepositorio : IHabitoRepositorio
    {

        private readonly HabitoUsuarioContext _context;

        public HabitoRepositorio(HabitoUsuarioContext context)
        {
            _context = context;
        }

        public async Task<bool> ActualizarHabitoAsync(Habito habito)
        {
            var existente = await _context.Habitos
                .FirstOrDefaultAsync(h => h.IdHabito == habito.IdHabito && h.IdUsuario == habito.IdUsuario);

            if (existente == null) return false;

            _context.Entry(existente).CurrentValues.SetValues(habito);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Habito?> BuscarHabitoPorIdAsync(int idHabito, int idUsuario)
        {
            return await _context.Habitos
                .Include(h => h.IdFrecuenciaNavigation)
                .FirstOrDefaultAsync(h => h.IdHabito == idHabito && h.IdUsuario == idUsuario);
        }

        public async Task<int> CrearHabitoAsync(Habito habito)
        {
            _context.Habitos.Add(habito);
            await _context.SaveChangesAsync();
            return habito.IdHabito;
        }

        public async Task<bool> EliminarHabitoAsync(int idHabito, int idUsuario)
        {
            var habito = await _context.Habitos
                .FirstOrDefaultAsync(h => h.IdHabito == idHabito && h.IdUsuario == idUsuario);

            if (habito == null)
                return false;

            habito.Activo = false;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<(Habito habito, DateOnly? ultimaFecha)>> ListarHabitosConUltimaFechaAsync(int idUsuario)
        {
            var consulta = await _context.Habitos
                .Include(h => h.IdFrecuenciaNavigation)
                .Where(h => h.IdUsuario == idUsuario && h.Activo == true)
                .Select(h => new
                {
                    Habito = h,
                    UltimaFecha = h.RegistroHabitos
                        .Where(r => r.Cumplido == true && r.Activo == true)
                        .OrderByDescending(r => r.IdRegistroDiarioNavigation.Fecha)
                        .Select(r => r.IdRegistroDiarioNavigation.Fecha)
                        .FirstOrDefault()
                })
                .ToListAsync();

            return consulta.Select(x => (
                x.Habito,
                x.UltimaFecha == default(DateOnly) ? (DateOnly?)null : x.UltimaFecha
            )).ToList();
        }
    }
}
