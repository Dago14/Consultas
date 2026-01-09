using System;
using System.Collections.Generic;

namespace Consultas.Models.Entities;

public partial class Alumnos
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public decimal Calificacion { get; set; }
}
