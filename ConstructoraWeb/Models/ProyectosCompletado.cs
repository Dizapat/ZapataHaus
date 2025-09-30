using System;
using System.Collections.Generic;

namespace ConstructoraWeb.Models;

public partial class ProyectosCompletado
{
    public int ProyectoId { get; set; }

    public string? NombreProyecto { get; set; }

    public string? Descripcion { get; set; }

    public DateOnly? FechaInicio { get; set; }

    public DateOnly? FechaFin { get; set; }

    public string? Estado { get; set; }

    public string? CargoResponsable { get; set; }

    public string? Responsable { get; set; }
}
