using Rutina.Application.DTOs.Traceability;
using Rutina.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rutina.Application.Interfaces
{
    public interface ITrazabilidadRepositorio
    {
        // Registro diario
        Task<RegistroDiario?> BuscarRegistroDiarioAsync(int idUsuario, DateTime fecha);
        Task<int> CrearRegistroDiarioAsync(RegistroDiario registroDiario);
        Task<bool> ActualizarRegistroDiarioAsync(RegistroDiario registroDiario);
        Task<RegistroDiario?> ObtenerDiarioPorFechaAsync(int idUsuario, DateOnly fecha);

        // Registro por habito
        Task<RegistroHabito?> ExisteRegistroHabitoAsync(int idRegistroDiario, int idHabito);
        Task<int> CrearRegistroHabitoAsync(RegistroHabito registroHabito);
        Task<bool> ActualizarRegistroHabitoAsync(RegistroHabito registroHabito);

        // Registro de rachas
        Task<RachaDTO> CalcularRachasAsync(int idUsuario, int idHabito);
    }
}
