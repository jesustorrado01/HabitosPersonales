using System;
using System.Collections.Generic;

namespace Rutina.Domain.Entities;

public partial class RegistroDiario
{
    public int IdRegistroDiario { get; set; }

    public int IdUsuario { get; set; }

    public int? Animo { get; set; }

    public DateOnly Fecha { get; set; }

    public string? Nota { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public bool? Activo { get; set; }

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;

    public virtual ICollection<RegistroHabito> RegistroHabitos { get; set; } = new List<RegistroHabito>();
}
