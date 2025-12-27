using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ReservaHora.Services;

namespace ReservaHora.Pages
{
    public class HoraModel : PageModel
    {
        private readonly ReservaService _svc;
        public HoraModel(ReservaService svc) => _svc = svc;

        [BindProperty(SupportsGet = true)]
        public int ServicioId { get; set; }

        [BindProperty(SupportsGet = true)]
        public DateOnly Fecha { get; set; }

        public List<Slot> Slots { get; set; } = [];

        public async Task<IActionResult> OnGetAsync()
        {
            if (ServicioId <= 0) return RedirectToPage("/Index");
            Slots = await _svc.GetDisponibilidadAsync(ServicioId, Fecha);
            return Page();
        }
    }
}
