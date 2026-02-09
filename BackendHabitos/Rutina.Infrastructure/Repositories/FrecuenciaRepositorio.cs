using Microsoft.EntityFrameworkCore;
using Rutina.Application.Interfaces;
using Rutina.Domain.Entities;
using Rutina.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rutina.Infrastructure.Repositories
{
    public class FrecuenciaRepositorio : IFrecuenciaRepositorio
    {

        private readonly HabitoUsuarioContext _context;

        public FrecuenciaRepositorio(HabitoUsuarioContext context)
        {
            _context = context;
        }

        public async Task<int> CrearFrecuenciaAsync(Frecuencium frecuencium)
        {
            await _context.Frecuencia.AddAsync(frecuencium);
            await _context.SaveChangesAsync();
            return frecuencium.IdFrecuencia;
        }

        public async Task<bool> ActualizarFrecuenciaAsync(Frecuencium frecuencium)
        {
            _context.Frecuencia.Update(frecuencium);
            int filasAfectadas = await _context.SaveChangesAsync();
            return filasAfectadas > 0;
        }

        public async Task<Frecuencium?> BuscarFrecuenciaPorIdAsync(int idFrecuencia)
        {
            return await _context.Frecuencia
                .FirstOrDefaultAsync(f => f.IdFrecuencia == idFrecuencia);
        }

        public Task<List<Frecuencium>> ListarFrecuenciasAsync()
        {
            return _context.Frecuencia
                .Where(f => f.Activo == true)
                .ToListAsync();
        }

        public async Task<bool> EliminarFrecuenciaAsync(int idFrecuencia)
        {
            var frecuencia = await _context.Frecuencia
                .FirstOrDefaultAsync(f => f.IdFrecuencia == idFrecuencia && f.Activo == true);

            if (frecuencia == null)
            {
                return false;
            }

            frecuencia.Activo = false;
            await _context.SaveChangesAsync();

            return true;
        }

        //Métodos adicionales
        public async Task<bool> ExisteFrecuenciaConNombreAsync(string nombre)
        {
            return await _context.Frecuencia
                .AnyAsync(f => f.Nombre.ToLower() == nombre.ToLower() && f.Activo == true);
        }

    }
}
