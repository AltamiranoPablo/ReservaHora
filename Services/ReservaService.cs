using Microsoft.EntityFrameworkCore;
using ReservaHora.Models;

namespace ReservaHora.Services
{
    public record Slot(TimeOnly Hora, bool Disponible);

    public class ReservaService
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _cfg;

        public ReservaService(AppDbContext db, IConfiguration cfg)
        {
            _db = db;
            _cfg = cfg;
        }

        public async Task<List<Slot>> GetDisponibilidadAsync(int servicioId, DateOnly fecha)
        {
            int startHour = _cfg.GetValue<int>("Booking:StartHour");
            int endHour = _cfg.GetValue<int>("Booking:EndHour");
            int slotMinutes = _cfg.GetValue<int>("Booking:SlotMinutes");

            // Horas base
            var horas = new List<TimeOnly>();
            var t = new TimeOnly(startHour, 0);
            var end = new TimeOnly(endHour, 0);

            while (t < end)
            {
                horas.Add(t);
                t = t.AddMinutes(slotMinutes);
            }

            // Ocupadas (Confirmadas)
            var ocupadas = await _db.Reservas
                .Where(r => r.IdServicio == servicioId
                         && r.FechaReserva == fecha
                         && r.EstadoReserva == "Confirmada")
                .Select(r => r.HoraReserva)
                .ToListAsync();

            var ocupadasSet = ocupadas.ToHashSet();

            return horas.Select(h => new Slot(h, !ocupadasSet.Contains(h))).ToList();
        }

        public async Task<(bool ok, string? error, int? idReserva)> CrearReservaAsync(
            int servicioId, DateOnly fecha, TimeOnly hora,
            string nombre, string correo, string? telefono, string? comentario)
        {
            // Validaciones mínimas (las “formales” van en UI también)
            if (string.IsNullOrWhiteSpace(nombre)) return (false, "El nombre es obligatorio.", null);
            if (string.IsNullOrWhiteSpace(correo)) return (false, "El correo es obligatorio.", null);

            // Validar conflicto
            bool existe = await _db.Reservas.AnyAsync(r =>
                r.IdServicio == servicioId &&
                r.FechaReserva == fecha &&
                r.HoraReserva == hora &&
                r.EstadoReserva == "Confirmada");

            if (existe) return (false, "La hora seleccionada ya no está disponible.", null);

            var reserva = new Reservas
            {
                IdServicio = servicioId,
                FechaReserva = fecha,
                HoraReserva = hora,
                NombreUsuario = nombre.Trim(),
                CorreoUsuario = correo.Trim(),
                TelefonoUsuario = string.IsNullOrWhiteSpace(telefono) ? null : telefono.Trim(),
                Comentario = string.IsNullOrWhiteSpace(comentario) ? null : comentario.Trim(),
                EstadoReserva = "Confirmada",
                FechaCreacion = DateTime.Now
            };

            _db.Reservas.Add(reserva);

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // Si el índice único filtrado bloquea por carrera (dos usuarios al mismo tiempo)
                return (false, "La hora seleccionada ya no está disponible.", null);
            }

            return (true, null, reserva.IdReserva);
        }

        public async Task<bool> CancelarReservaAsync(int idReserva)
        {
            var r = await _db.Reservas.FirstOrDefaultAsync(x => x.IdReserva == idReserva);
            if (r is null) return false;
            if (r.EstadoReserva != "Confirmada") return true;

            r.EstadoReserva = "Cancelada";
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
