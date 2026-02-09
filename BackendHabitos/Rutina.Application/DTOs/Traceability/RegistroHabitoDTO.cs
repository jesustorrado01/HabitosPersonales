using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rutina.Application.DTOs.Traceability
{
    public class RegistroHabitoDTO
    {
        public int? IdRegistroHabito { get; set; }
        public int? IdRegistroDiario { get; set; }
        public int IdHabito { get; set; }
        public Boolean Cumplido { get; set; }
    }
}
