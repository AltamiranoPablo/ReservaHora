using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ReservaHora.Services;
using System.ComponentModel.DataAnnotations;

namespace ReservaHora.Pages
{
    public class DatosModel : PageModel
    {
        private readonly ReservaService _svc;
        public DatosModel(ReservaService svc) => _svc = svc;

        [BindProperty(SupportsGet = true)]
        public int ServicioId { get; set; }

        [BindProperty(SupportsGet = true)]
        public DateOnly Fecha { get; set; }

        [BindProperty(SupportsGet = true)]
        public string Hora { get; set; } = "09:00";

        [BindProperty, Required(ErrorMessage = "El nombre es obligatorio.")]
        public string Nombre { get; set; } = "";

        [BindProperty, Required(ErrorMessage = "El correo es obligatorio."), EmailAddress(ErrorMessage = "Ingresa un correo válido.")]
        public string Correo { get; set; } = "";

        [BindProperty]
        public string? Telefono { get; set; }

        [BindProperty]
        public string? Comentario { get; set; }

        public string? ErrorMsg { get; set; }

        public IActionResult OnGet()
        {
            if (ServicioId <= 0) return RedirectToPage("/Index");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            if (!TimeOnly.TryParse(Hora, out var hora))
            {
                ErrorMsg = "Hora inválida.";
                return Page();
            }

            var (ok, error, id) = await _svc.CrearReservaAsync(
                ServicioId, Fecha, hora, Nombre, Correo, Telefono, Comentario);

            if (!ok)
            {
                ErrorMsg = error;
                return Page();
            }

            return Redirect($"/Confirmacion?idReserva={id}");
        }
    }
}
