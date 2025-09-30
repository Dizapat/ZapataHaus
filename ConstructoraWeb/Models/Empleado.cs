using System;
using System.Collections.Generic;

namespace ConstructoraWeb.Models;

public partial class Empleado
{
    public int Id { get; set; }

    public int? UsuarioId { get; set; }

    public string? Cargo { get; set; }

    public string? Telefono { get; set; }

    public string? Email { get; set; }

    public DateOnly? FechaIngreso { get; set; }

    public virtual ICollection<Proyecto> Proyectos { get; set; } = new List<Proyecto>();

    public virtual Usuario? Usuario { get; set; }
}
