using System;
using System.Collections.Generic;

namespace Rutina.Domain.Entities;

public partial class RegistroHabito
{
    public int IdRegistroHabito { get; set; }

    public int IdRegistroDiario { get; set; }

    public int IdHabito { get; set; }

    public bool? Cumplido { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public bool? Activo { get; set; }

    public virtual Habito IdHabitoNavigation { get; set; } = null!;

    public virtual RegistroDiario IdRegistroDiarioNavigation { get; set; } = null!;
}
