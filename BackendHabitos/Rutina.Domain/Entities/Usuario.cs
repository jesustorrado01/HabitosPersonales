using System;
using System.Collections.Generic;

namespace Rutina.Domain.Entities;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string Nombre { get; set; } = null!;

    public string CorreoElectronico { get; set; } = null!;

    public string ContrasenaHash { get; set; } = null!;

    public DateTime? FechaRegistro { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<Habito> Habitos { get; set; } = new List<Habito>();

    public virtual ICollection<RegistroDiario> RegistroDiarios { get; set; } = new List<RegistroDiario>();
}
