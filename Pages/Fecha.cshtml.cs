
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ReservaHora.Models;

namespace ReservaHora.Pages
{
    public class FechaModel : PageModel
    {
        private readonly AppDbContext _db;
        public FechaModel(AppDbContext db) => _db = db;

        [BindProperty(SupportsGet = true)]
        public int ServicioId { get; set; }

        [BindProperty]
        public DateOnly Fecha { get; set; } = DateOnly.FromDateTime(DateTime.Today);

        public Servicios? Servicio { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            Servicio = await _db.Servicios.FirstOrDefaultAsync(s => s.IdServicio == ServicioId && s.Activo);
            if (Servicio is null) return RedirectToPage("/Index");
            return Page();
        }

        public IActionResult OnPost()
        {
            return Redirect($"/Hora?servicioId={ServicioId}&fecha={Fecha:yyyy-MM-dd}");
        }
    }
}
