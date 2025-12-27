using System;
using System.Collections.Generic;

namespace ReservaHora.Models;

public partial class Servicios
{
    public int IdServicio { get; set; }

    public string NombreServicio { get; set; } = null!;

    public int DuracionMinutos { get; set; }

    public bool Activo { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual ICollection<Reservas> Reservas { get; set; } = new List<Reservas>();
}
