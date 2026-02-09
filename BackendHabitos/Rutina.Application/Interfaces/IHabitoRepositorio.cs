using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Rutina.Application.DTOs.Habit;
using Rutina.Domain.Entities;

namespace Rutina.Application.Interfaces
{
    public interface IHabitoRepositorio
    {

        Task<int> CrearHabitoAsync(Habito habito);
        Task<bool> ActualizarHabitoAsync(Habito habito);
        Task<Habito?> BuscarHabitoPorIdAsync(int idHabito, int idUsuario);
        Task<List<(Habito habito, DateOnly? ultimaFecha)>> ListarHabitosConUltimaFechaAsync(int idUsuario);
        Task<bool> EliminarHabitoAsync(int idHabito, int idUsuario);
    }
}
