using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rutina.Application.DTOs.Report
{
    public class ReporteDTO
    {
        public string Etiqueta { get; set; } = string.Empty;
        public double PorcentajeCumplimiento { get; set; }
        public double PorcentajeAnimo { get; set; }
        public int TotalCumplidos { get; set; }
    }
}
