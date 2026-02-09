using Rutina.Application.Interfaces;
using Rutina.Domain.Entities;
using Rutina.Infrastructure.Data;
using Rutina.Application.DTOs.Traceability;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rutina.Infrastructure.Repositories
{
    public class TrazabilidadRepositorio : ITrazabilidadRepositorio
    {

        private readonly HabitoUsuarioContext _context;

        public TrazabilidadRepositorio(HabitoUsuarioContext context)
        {
            _context = context;
        }

        public async Task<RegistroDiario?> BuscarRegistroDiarioAsync(int idUsuario, DateTime fecha)
        {
            return await _context.RegistroDiarios
                .Where(rd => rd.IdUsuario == idUsuario && rd.Fecha == DateOnly.FromDateTime(fecha))
                .FirstOrDefaultAsync();
        }

        public async Task<int> CrearRegistroDiarioAsync(RegistroDiario registroDiario)
        {
            _context.RegistroDiarios.Add(registroDiario);
            await _context.SaveChangesAsync();
            return registroDiario.IdRegistroDiario;
        }

        public async Task<bool> ActualizarRegistroDiarioAsync(RegistroDiario registroDiario)
        {
            var existente = await _context.RegistroDiarios.FindAsync(registroDiario.IdRegistroDiario);

            if (existente == null) return false;

            existente.Animo = registroDiario.Animo;
            existente.Nota = registroDiario.Nota;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> CrearRegistroHabitoAsync(RegistroHabito registroHabito)
        {
            _context.RegistroHabitos.Add(registroHabito);
            await _context.SaveChangesAsync();
            return registroHabito.IdRegistroHabito;
        }
        public async Task<bool> ActualizarRegistroHabitoAsync(RegistroHabito registroHabito)
        {
            var existente = await _context.RegistroHabitos.FindAsync(registroHabito.IdRegistroHabito);
            if (existente == null) return false;

            existente.Cumplido = registroHabito.Cumplido;
            await _context.SaveChangesAsync();
            return true;

        }

        public async Task<RegistroHabito?> ExisteRegistroHabitoAsync(int idRegistroDiario, int idHabito)
        {
            return await _context.RegistroHabitos
                    .FirstOrDefaultAsync(rh => rh.IdRegistroDiario == idRegistroDiario && rh.IdHabito == idHabito);
        }

        public async Task<RachaDTO> CalcularRachasAsync(int idUsuario, int idHabito)
        {
            var resultado = await _context.Database
                .SqlQuery<RachaDTO>($"EXEC sp_CalcularRachas @IdUsuario={idUsuario}, @IdHabito={idHabito}")
                .ToListAsync();
            return resultado.FirstOrDefault() ?? new RachaDTO { RachaActual = 0, RachaMaxima = 0 };
        }

        public async Task<RegistroDiario?> ObtenerDiarioPorFechaAsync(int idUsuario, DateOnly fecha)
        {
            return await _context.RegistroDiarios
                .FirstOrDefaultAsync(rd => rd.IdUsuario == idUsuario && rd.Fecha == fecha && rd.Activo == true);
        }
    }
}
