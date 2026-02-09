using Rutina.Application.DTOs.Register;
using Rutina.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rutina.Application.Interfaces
{
    public interface IUsuarioRepositorio
    {
        Task<int> CrearUsuarioAsync(Usuario usuario);
    }
}
