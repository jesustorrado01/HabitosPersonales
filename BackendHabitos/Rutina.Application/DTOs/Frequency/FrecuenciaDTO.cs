using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rutina.Application.DTOs.Frequency
{
    public  class FrecuenciaDTO
    {
        public int? IdFrecuencia { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public DateTime? FechaRegistro { get; set; }
        public Boolean? Activo { get; set; }
    }
}
