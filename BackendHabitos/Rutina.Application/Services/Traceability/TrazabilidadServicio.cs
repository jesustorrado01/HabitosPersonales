using Rutina.Application.DTOs.Traceability;
using Rutina.Application.Interfaces;
using Rutina.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rutina.Application.Services.Traceability
{
    public class TrazabilidadServicio
    {
        private readonly ITrazabilidadRepositorio _trazabilidadRepositorio;

        public TrazabilidadServicio(ITrazabilidadRepositorio trazabilidadRepositorio)
        {
            _trazabilidadRepositorio = trazabilidadRepositorio;
        }

        public async Task<bool> GestionarCumplimientoHabitoAsync(int idUsuario, RegistroHabitoDTO dto)
        {
            DateTime fechaRegistro = DateTime.Today;
            if (fechaRegistro.Date > DateTime.Today)
            {
                throw new InvalidOperationException("No se puede registrar hábitos en el futuro.");
            }

            var registroDiario = await _trazabilidadRepositorio.BuscarRegistroDiarioAsync(idUsuario, fechaRegistro);
            int idRegistroDiario;
            if (registroDiario == null)
            {
                var nuevoDiario = new RegistroDiario
                {
                    IdUsuario = idUsuario,
                    Fecha = DateOnly.FromDateTime(fechaRegistro),
                    Animo = null,
                    Nota = string.Empty,
                    Activo = true,
                    FechaRegistro = DateTime.UtcNow
                };
                idRegistroDiario = await _trazabilidadRepositorio.CrearRegistroDiarioAsync(nuevoDiario);
            }
            else
            {
                idRegistroDiario = registroDiario.IdRegistroDiario;
            }

            var registroHabitoExistente = await _trazabilidadRepositorio.ExisteRegistroHabitoAsync(idRegistroDiario, dto.IdHabito);
            if (registroHabitoExistente != null)
            {
                registroHabitoExistente.Cumplido = dto.Cumplido;
                return await _trazabilidadRepositorio.ActualizarRegistroHabitoAsync(registroHabitoExistente);
            }
            else
            {
                var nuevoRegistroHabito = new RegistroHabito
                {
                    IdRegistroDiario = idRegistroDiario,
                    IdHabito = dto.IdHabito,
                    Cumplido = dto.Cumplido,
                    Activo = true,
                    FechaRegistro = DateTime.UtcNow
                };
                var idGenerado = await _trazabilidadRepositorio.CrearRegistroHabitoAsync(nuevoRegistroHabito);
                return idGenerado > 0;
            }
        }

        public async Task<bool> RegistrarEstadoAnimoAsync(RegistroDiarioDTO dto)
        {
            if (dto.Fecha.Date > DateTime.Today)
            {
                throw new InvalidOperationException("No se puede calificar un día futuro.");
            }

            var registroDiario = await _trazabilidadRepositorio.BuscarRegistroDiarioAsync(dto.IdUsuario, dto.Fecha);
            if (registroDiario == null)
            {
                var nuevoDiario = new RegistroDiario
                {
                    IdUsuario = dto.IdUsuario,
                    Fecha = DateOnly.FromDateTime(dto.Fecha),
                    Animo = dto.Animo,
                    Nota = dto.Nota ?? string.Empty,
                    Activo = true,
                    FechaRegistro = DateTime.UtcNow
                };
                await _trazabilidadRepositorio.CrearRegistroDiarioAsync(nuevoDiario);
            }
            else
            {
                registroDiario.Animo = dto.Animo;
                registroDiario.Nota = dto.Nota ?? registroDiario.Nota;
                await _trazabilidadRepositorio.ActualizarRegistroDiarioAsync(registroDiario);
            }
            return true;
        }

        public async Task<DiarioHoyDTO?> ObtenerDiarioHoyAsync(int idUsuario)
        {
            var fechaHoy = DateOnly.FromDateTime(DateTime.Today);

            var diario = await _trazabilidadRepositorio.ObtenerDiarioPorFechaAsync(idUsuario, fechaHoy);

            var registro = await _trazabilidadRepositorio.BuscarRegistroDiarioAsync(idUsuario, DateTime.Today);

            if (registro == null) return null;

            return new DiarioHoyDTO
            {
                Animo = registro.Animo,
                Nota = registro.Nota
            };
        }

        public async Task<RachaDTO> ObtenerRachasHabitosAsync(int idUsario, int idHabito)
        {
            return await _trazabilidadRepositorio.CalcularRachasAsync(idUsario, idHabito);
        }

    }
}
