using System;
using System.Collections.Generic;

namespace ConstructoraWeb.Models;

public partial class ProyectosVendido
{
    public int Id { get; set; }

    public string NombreProyecto { get; set; } = null!;

    public decimal Precio { get; set; }

    public string Ubicacion { get; set; } = null!;

    public string NombreCliente { get; set; } = null!;
}
