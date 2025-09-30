using System;
using System.Collections.Generic;

namespace ConstructoraWeb.Models;

public partial class Usuario
{
    public int Id { get; set; }

    public string? NombreCompleto { get; set; }

    public string Usuario1 { get; set; } = null!;

    public string Contrasena { get; set; } = null!;

    public string? Rol { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<Empleado> Empleados { get; set; } = new List<Empleado>();
}
