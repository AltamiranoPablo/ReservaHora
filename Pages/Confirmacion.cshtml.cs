using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ReservaHora.Models;

namespace ReservaHora.Pages
{
    public class ConfirmacionModel : PageModel
    {
        private readonly AppDbContext _db;
        public ConfirmacionModel(AppDbContext db) => _db = db;

        [BindProperty(SupportsGet = true)]
        public int IdReserva { get; set; }

        public Reservas? Reserva { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            Reserva = await _db.Reservas
                .Include(r => r.IdServicioNavigation)
                .FirstOrDefaultAsync(r => r.IdReserva == IdReserva);

            if (Reserva is null) return RedirectToPage("/Index");
            return Page();
        }
    }
}
