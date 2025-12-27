using System;
using System.Collections.Generic;

namespace ReservaHora.Models;

public partial class Reservas
{
    public int IdReserva { get; set; }

    public int IdServicio { get; set; }

    public DateOnly FechaReserva { get; set; }

    public TimeOnly HoraReserva { get; set; }

    public string NombreUsuario { get; set; } = null!;

    public string CorreoUsuario { get; set; } = null!;

    public string? TelefonoUsuario { get; set; }

    public string? Comentario { get; set; }

    public string EstadoReserva { get; set; } = null!;

    public DateTime FechaCreacion { get; set; }

    public virtual Servicios IdServicioNavigation { get; set; } = null!;
}
