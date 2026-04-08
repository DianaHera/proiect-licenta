using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FoodWorld.Data;
using FoodWorld.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FoodWorld.Pages.Retete
{
    public class IndexModel : PageModel
    {
        private readonly FoodWorldContext _context;

        public IndexModel(FoodWorldContext context)
        {
            _context = context;
        }

        public List<string> Categorii { get; set; } = new() { "Toate", "Desert", "Snack", "Breakfast", "Quick recipe", "Bread", "Lunch" };

        [BindProperty(SupportsGet = true)]
        public string? CategorieSelectata { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SortareData { get; set; } = "Nou"; // implicit cele mai noi

        public IList<Reteta> Reteta { get; set; } = default!;

        [BindProperty(SupportsGet = true)]
        public string? SearchString { get; set; }

        public async Task OnGetAsync()
        {
            var query = _context.Retete
                .Include(r => r.ReteteCategorii)
                    .ThenInclude(rc => rc.Categorie)
                .AsQueryable();

            if (!string.IsNullOrEmpty(SearchString))
            {
                var search = SearchString.ToLower();
                query = query.Where(r => r.Titlu.ToLower().Contains(search) || r.Ingrediente.ToLower().Contains(search));
            }

            if (!string.IsNullOrEmpty(CategorieSelectata) && CategorieSelectata != "Toate")
            {
                query = query.Where(r => r.ReteteCategorii.Any(rc => rc.Categorie.Nume == CategorieSelectata));
            }

            query = SortareData == "Vechi"
                ? query.OrderBy(r => r.DataPublicare)
                : query.OrderByDescending(r => r.DataPublicare);

            Reteta = await query.ToListAsync();
        }
    }
}
