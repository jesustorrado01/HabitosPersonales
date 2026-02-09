using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rutina.Application.DTOs.Habit
{
    public class HabitoDetalleDTO
    {
        public int? IdHabito { get; set; }
        public int? IdUsuario { get; set; }
        public int IdFrecuencia { get; set; }
        public string NombreFrecuencia { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public int ObjetivoNumerico { get; set; }
        public Boolean? Activo { get; set; }

        // Campos para análisis
        public int DiasSinPracticar { get; set; }
        public bool EstaAbandonado { get; set; }
    }
}
