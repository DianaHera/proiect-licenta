using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FoodWorld.Data;
using FoodWorld.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FoodWorld.Pages.Lectii
{
    public class IndexModel : PageModel
    {
        private readonly FoodWorldContext _context;

        public IndexModel(FoodWorldContext context)
        {
            _context = context;
        }

        public IList<Lectie> Lectie { get; set; } = default!;

        [BindProperty(SupportsGet = true)]
        public string? SearchString { get; set; }

        public async Task OnGetAsync()
        {
            var query = _context.Lectii.AsQueryable();

            if (!string.IsNullOrEmpty(SearchString))
            {
                query = query.Where(l =>
                    l.Titlu.Contains(SearchString) ||
                    l.Continut.Contains(SearchString));
            }

            Lectie = await query.ToListAsync();
        }
    }
}
