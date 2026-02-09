using Rutina.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rutina.Application.Interfaces
{
    public interface IFrecuenciaRepositorio
    {
        Task<int> CrearFrecuenciaAsync(Frecuencium frecuencium);
        Task<bool> ActualizarFrecuenciaAsync(Frecuencium frecuencium);
        Task<Frecuencium?> BuscarFrecuenciaPorIdAsync(int idFrecuencia);
        Task<List<Frecuencium>> ListarFrecuenciasAsync();
        Task<bool> EliminarFrecuenciaAsync(int idFrecuencia);

        // Métodos adicionales
        Task<bool> ExisteFrecuenciaConNombreAsync(string nombre);
    }
}
