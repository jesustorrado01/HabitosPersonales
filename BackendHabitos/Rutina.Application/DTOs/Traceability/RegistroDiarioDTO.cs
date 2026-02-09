using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rutina.Application.DTOs.Traceability
{
    public class RegistroDiarioDTO
    {
        public int? IdRegistroDiario { get; set; }
        public int IdUsuario { get; set; }
        public int Animo { get; set; }
        public DateTime Fecha { get; set; }
        public string Nota { get; set; } = string.Empty;
    }
}
