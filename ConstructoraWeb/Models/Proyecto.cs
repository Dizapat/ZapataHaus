using System;
using System.Collections.Generic;

namespace ConstructoraWeb.Models;

public partial class Proyecto
{
    public int Id { get; set; }

    public string? NombreProyecto { get; set; }

    public string? Descripcion { get; set; }

    public DateOnly? FechaInicio { get; set; }

    public DateOnly? FechaFin { get; set; }

    public string? Estado { get; set; }

    public int? ResponsableId { get; set; }

    public virtual Empleado? Responsable { get; set; }

    public virtual ICollection<Cliente> Clientes { get; set; } = new List<Cliente>();
}
