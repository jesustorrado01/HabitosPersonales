using System;
using System.Collections.Generic;

namespace Rutina.Domain.Entities;

public partial class Frecuencium
{
    public int IdFrecuencia { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<Habito> Habitos { get; set; } = new List<Habito>();
}
