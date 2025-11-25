using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PROIECT_Web.Data;
using PROIECT_Web.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PROIECT_Web.Pages.Lectii
{
    public class IndexModel : PageModel
    {
        private readonly PROIECT_WebContext _context;

        public IndexModel(PROIECT_WebContext context)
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
