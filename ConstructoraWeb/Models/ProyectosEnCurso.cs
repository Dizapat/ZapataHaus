using System;
using System.Collections.Generic;

namespace ConstructoraWeb.Models;

public partial class ProyectosEnCurso
{
    public int Id { get; set; }

    public string? Nombre { get; set; }

    public string? Descripcion { get; set; }

    public DateOnly? FechaInicio { get; set; }

    public string? Responsable { get; set; }
}
