using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ReservaHora.Models;
using ReservaHora.Services;

namespace ReservaHora.Pages
{
    public class MisReservasModel : PageModel
    {
        private readonly AppDbContext _db;
        private readonly ReservaService _svc;

        public MisReservasModel(AppDbContext db, ReservaService svc)
        {
            _db = db;
            _svc = svc;
        }

        [BindProperty]
        public string Correo { get; set; } = "";

        public List<Reservas> Reservas { get; set; } = [];

        public async Task OnGetAsync(string? correo)
        {
            if (!string.IsNullOrWhiteSpace(correo))
            {
                Correo = correo;
                await CargarAsync();
            }
        }

        public async Task<IActionResult> OnPostBuscarAsync()
        {
            await CargarAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostCancelarAsync(int idReserva)
        {
            await _svc.CancelarReservaAsync(idReserva);
            await CargarAsync();
            return Page();
        }

        private async Task CargarAsync()
        {
            var email = (Correo ?? "").Trim();
            if (string.IsNullOrWhiteSpace(email))
            {
                Reservas = [];
                return;
            }

            Reservas = await _db.Reservas
                .Include(r => r.IdServicioNavigation)
                .Where(r => r.CorreoUsuario == email)
                .OrderByDescending(r => r.FechaReserva)
                .ThenByDescending(r => r.HoraReserva)
                .ToListAsync();
        }
    }
}
