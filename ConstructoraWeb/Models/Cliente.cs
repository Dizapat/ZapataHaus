using System;
using System.Collections.Generic;

namespace ConstructoraWeb.Models;

public partial class Cliente
{
    public int Id { get; set; }

    public string? NombreCliente { get; set; }

    public string? Telefono { get; set; }

    public string? Email { get; set; }

    public string? Direccion { get; set; }

    public virtual ICollection<Proyecto> Proyectos { get; set; } = new List<Proyecto>();
}
