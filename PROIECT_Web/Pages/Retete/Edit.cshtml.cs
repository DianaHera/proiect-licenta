using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PROIECT_Web.Data;
using PROIECT_Web.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace PROIECT_Web.Pages.Retete
{
    [Authorize(Roles = "Admin")]
    public class EditModel : PageModel
    {
        private readonly PROIECT_WebContext _context;

        public EditModel(PROIECT_WebContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Reteta Reteta { get; set; } = default!;

        [BindProperty]
        public List<int> CategoriiSelectate { get; set; } = new();

        public MultiSelectList CategoriiDisponibile { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            Reteta = await _context.Retete
                .Include(r => r.ReteteCategorii)
                    .ThenInclude(rc => rc.Categorie)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (Reteta == null)
                return NotFound();

            CategoriiSelectate = Reteta.ReteteCategorii.Select(rc => rc.CategorieId).ToList();

            CategoriiDisponibile = new MultiSelectList(await _context.Categorii.ToListAsync(), "Id", "Nume", CategoriiSelectate);

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var retetaExistenta = await _context.Retete
                .Include(r => r.ReteteCategorii)
                .FirstOrDefaultAsync(r => r.Id == Reteta.Id);

            if (retetaExistenta == null)
                return NotFound();

            // Update simple fields
            retetaExistenta.Titlu = Reteta.Titlu;
            retetaExistenta.Ingrediente = Reteta.Ingrediente;
            retetaExistenta.Instructiuni = Reteta.Instructiuni;
            retetaExistenta.DataPublicare = Reteta.DataPublicare;

            // Update categories
            retetaExistenta.ReteteCategorii.Clear();
            foreach (var catId in CategoriiSelectate)
            {
                retetaExistenta.ReteteCategorii.Add(new RetetaCategorie
                {
                    CategorieId = catId,
                    RetetaId = retetaExistenta.Id
                });
            }

            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");
        }
    }
}
