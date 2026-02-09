using System;
using System.Collections.Generic;

namespace Rutina.Domain.Entities;

public partial class Habito
{
    public int IdHabito { get; set; }

    public int IdUsuario { get; set; }

    public int IdFrecuencia { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public int? ObjetivoNumerico { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public bool? Activo { get; set; }

    public virtual Frecuencium IdFrecuenciaNavigation { get; set; } = null!;

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;

    public virtual ICollection<RegistroHabito> RegistroHabitos { get; set; } = new List<RegistroHabito>();
}
