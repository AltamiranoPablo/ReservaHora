using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ReservaHora.Models;

namespace ReservaHora.Pages { 

    public class IndexModel : PageModel
    {
        private readonly AppDbContext _db;
        public IndexModel(AppDbContext db) => _db = db;

        public List<Servicios> Servicios { get; set; } = [];

        public async Task OnGetAsync()
        {
            Servicios = await _db.Servicios
                .Where(s => s.Activo)
                .OrderBy(s => s.NombreServicio)
                .ToListAsync();
        }
    }
}
