using Rutina.Application.DTOs.Frequency;
using Rutina.Application.Interfaces;
using Rutina.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rutina.Application.Services.Frequency
{
    public class FrecuenciaServicio
    {
        private readonly IFrecuenciaRepositorio _frecuenciaRepositorio;

        public FrecuenciaServicio(IFrecuenciaRepositorio frecuenciaRepositorio)
        {
            _frecuenciaRepositorio = frecuenciaRepositorio;
        }

        public async Task<int> CrearFrecuenciaAsync(FrecuenciaDTO parametros)
        {
            if (string.IsNullOrWhiteSpace(parametros.Nombre))
                throw new ArgumentException("El nombre de la frecuencia es obligatorio.");

            var existe = await _frecuenciaRepositorio.ExisteFrecuenciaConNombreAsync(parametros.Nombre);
            if (existe)
                throw new InvalidOperationException("Ya existe una frecuencia con el mismo nombre.");

            var nuevaFrecuencia = new Frecuencium
            {
                Nombre = parametros.Nombre.Trim(),
                Descripcion = parametros.Descripcion,
                FechaRegistro = DateTime.UtcNow,
                Activo = true
            };

            return await _frecuenciaRepositorio.CrearFrecuenciaAsync(nuevaFrecuencia);
        }

        public async Task ActualizarFrecuenciaAsync(int idFrecuencia, FrecuenciaDTO parametros)
        {
            if (string.IsNullOrWhiteSpace(parametros.Nombre))
                throw new ArgumentException("El nombre de la frecuencia es obligatorio.");

            var frecuencia = await _frecuenciaRepositorio.BuscarFrecuenciaPorIdAsync(idFrecuencia);
            if (frecuencia == null)
                throw new KeyNotFoundException("No se encontró la frecuencia especificada.");

            if (frecuencia.Activo == false) 
                throw new InvalidOperationException("No se puede actualizar una frecuencia inactiva.");

            var existeNombre = await _frecuenciaRepositorio.ExisteFrecuenciaConNombreAsync(parametros.Nombre);

            if (existeNombre && !frecuencia.Nombre.Equals(parametros.Nombre, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Ya existe una frecuencia con el mismo nombre.");

            frecuencia.Nombre = parametros.Nombre.Trim();
            frecuencia.Descripcion = parametros.Descripcion;

            var actualizar = await _frecuenciaRepositorio.ActualizarFrecuenciaAsync(frecuencia);

            if (!actualizar)
                throw new Exception("Error al actualizar la frecuencia.");
        }

        public async Task<List<FrecuenciaDTO>> ListarFrecuenciaAsync()
        {
            var listarEntidades = await _frecuenciaRepositorio.ListarFrecuenciasAsync();
            return listarEntidades.Select(f => new FrecuenciaDTO
            {
                IdFrecuencia = f.IdFrecuencia,
                Nombre = f.Nombre,
                Descripcion = f.Descripcion,
                FechaRegistro = f.FechaRegistro,
                Activo = f.Activo
            }).ToList();
        }

        public async Task<FrecuenciaDTO?> ObtenerFrecuenciaPorIdAsync(int idFrecuencia)
        {
            var entidad = await _frecuenciaRepositorio.BuscarFrecuenciaPorIdAsync(idFrecuencia);
            if (entidad == null || entidad.Activo == false) return null;

            return new FrecuenciaDTO
            {
                IdFrecuencia = entidad.IdFrecuencia,
                Nombre = entidad.Nombre,
                Descripcion = entidad.Descripcion,
                FechaRegistro = entidad.FechaRegistro,
                Activo = entidad.Activo
            };
        }

        public async Task EliminarFrecuenciaAsync(int idFrecuencia)
        {
            var frecuencia = await _frecuenciaRepositorio.BuscarFrecuenciaPorIdAsync(idFrecuencia);
            if (frecuencia == null)
                throw new KeyNotFoundException("No se encontró la frecuencia especificada.");
            if (frecuencia.Activo == false)
                throw new InvalidOperationException("La frecuencia ya está inactiva.");
            var eliminar = await _frecuenciaRepositorio.EliminarFrecuenciaAsync(idFrecuencia);
            if (!eliminar)
                throw new Exception("Error al eliminar la frecuencia.");
        }
    }
}
