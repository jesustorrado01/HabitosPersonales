using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Rutina.Application.DTOs.Habit;
using Rutina.Application.Interfaces;
using Rutina.Domain.Entities;

namespace Rutina.Application.Services.Habit
{
    public class HabitoServicio
    {
        private readonly IHabitoRepositorio _habitoRepositorio;
        private readonly IFrecuenciaRepositorio _frecuenciaRepositorio;

        public HabitoServicio(IHabitoRepositorio habitoRepositorio, IFrecuenciaRepositorio frecuenciaRepositorio)
        {
            _habitoRepositorio = habitoRepositorio;
            _frecuenciaRepositorio = frecuenciaRepositorio;
        }

        public async Task<int> crearHabitoAsync(HabitoDetalleDTO parametros, int idUsuario) {

            if (string.IsNullOrEmpty(parametros.Nombre))
            {
                throw new ArgumentException("El nombre del hábito es obligatorio.");
            }

            if (parametros.ObjetivoNumerico <= 0)
            {
                throw new ArgumentException("El objetivo numérico debe ser mayor a cero.");
            }

            var frecuencia = await _frecuenciaRepositorio.BuscarFrecuenciaPorIdAsync(parametros.IdFrecuencia);
            if (frecuencia == null || frecuencia.Activo == false)
            {
                throw new InvalidOperationException("La frecuencia seleccionada no es válida o está inactiva.");
            }

            var nuevoHabito = new Habito
            {
                IdUsuario = idUsuario,
                IdFrecuencia = parametros.IdFrecuencia,
                Nombre = parametros.Nombre.Trim(),
                Descripcion = parametros.Descripcion,
                ObjetivoNumerico = parametros.ObjetivoNumerico,
                FechaRegistro = DateTime.UtcNow,
                Activo = true
            };

            return await _habitoRepositorio.CrearHabitoAsync(nuevoHabito);
        }

        public async Task ActualizarHabitoAsync(HabitoDetalleDTO parametros, int idUsuario)
        {
            if (parametros.IdHabito == null || parametros.IdHabito <= 0)
            {
                throw new ArgumentException("El ID del hábito es obligatorio para la actualización.");
            }

            var habitoExistente = await _habitoRepositorio.BuscarHabitoPorIdAsync(parametros.IdHabito.Value, idUsuario);
            if (habitoExistente == null)
            {
                throw new InvalidOperationException("El hábito no existe o no pertenece al usuario.");
            }

            if (string.IsNullOrWhiteSpace(parametros.Nombre))
            {
                throw new ArgumentException("El nombre del hábito es obligatorio.");
            }

            if (parametros.ObjetivoNumerico <= 0)
            {
                throw new ArgumentException("El objetivo numérico debe ser mayor a cero.");
            }

            var frecuencia = await _frecuenciaRepositorio.BuscarFrecuenciaPorIdAsync(parametros.IdFrecuencia);
            if (frecuencia == null || frecuencia.Activo == false)
            {
                throw new InvalidOperationException("La frecuencia seleccionada no es válida o está inactiva.");
            }

            habitoExistente.IdFrecuencia = parametros.IdFrecuencia;
            habitoExistente.Nombre = parametros.Nombre.Trim();
            habitoExistente.Descripcion = parametros.Descripcion;
            habitoExistente.ObjetivoNumerico = parametros.ObjetivoNumerico;

            await _habitoRepositorio.ActualizarHabitoAsync(habitoExistente);
        }

        public async Task<HabitoDetalleDTO?> ObtenerHabitoPorIdAsync(int idHabito, int idUsuario)
        {
            var h = await _habitoRepositorio.BuscarHabitoPorIdAsync(idHabito, idUsuario);

            if (h == null) return null;

            return new HabitoDetalleDTO
            {
                IdHabito = h.IdHabito,
                IdUsuario = h.IdUsuario,
                IdFrecuencia = h.IdFrecuencia,
                NombreFrecuencia = h.IdFrecuenciaNavigation.Nombre,
                Nombre = h.Nombre,
                Descripcion = h.Descripcion,
                ObjetivoNumerico = h.ObjetivoNumerico ?? 0,
                Activo = h.Activo
            };
        }

        public async Task EliminarHabitoAsync(int idHabito, int idUsuario)
        {
            var eliminado = await _habitoRepositorio.EliminarHabitoAsync(idHabito, idUsuario);
            if (!eliminado) throw new InvalidOperationException("El hábito no existe o no se pudo eliminar.");
        }

        public async Task<List<HabitoDetalleDTO>> ObtenerHabitosPorUsuario(int idUsuario)
        {
            var resultados = await _habitoRepositorio.ListarHabitosConUltimaFechaAsync(idUsuario);

            var fechaHoy = DateOnly.FromDateTime(DateTime.Today);
            int diasParaConsiderarseAbandonado = 30;

            return resultados.Select(item =>
            {
                var h = item.habito;
                var ultimaFecha = item.ultimaFecha;
                int diasSinPracticar = 0;

                if (ultimaFecha.HasValue)
                {
                    diasSinPracticar = fechaHoy.DayNumber - ultimaFecha.Value.DayNumber;
                }
                else
                {
                    var fechaCreacion = DateOnly.FromDateTime(h.FechaRegistro.Value);
                    diasSinPracticar = fechaHoy.DayNumber - fechaCreacion.DayNumber;
                }

                return new HabitoDetalleDTO
                {
                    IdHabito = h.IdHabito,
                    Nombre = h.Nombre,
                    Descripcion = h.Descripcion,
                    IdFrecuencia = h.IdFrecuencia,
                    NombreFrecuencia = h.IdFrecuenciaNavigation.Nombre,
                    ObjetivoNumerico = h.ObjetivoNumerico ?? 0,
                    Activo = h.Activo,

                    DiasSinPracticar = diasSinPracticar,
                    EstaAbandonado = diasSinPracticar > diasParaConsiderarseAbandonado
                };

            }).ToList();
        }
    }
}
