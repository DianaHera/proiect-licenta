using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PROIECT_Web.Data;
using PROIECT_Web.Models;

namespace PROIECT_Web.Pages.Lectii
{
    [Authorize(Roles = "Admin")]

    public class DeleteModel : PageModel
    {
        private readonly PROIECT_Web.Data.PROIECT_WebContext _context;

        public DeleteModel(PROIECT_Web.Data.PROIECT_WebContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Lectie Lectie { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var lectie = await _context.Lectii.FirstOrDefaultAsync(m => m.Id == id);

            if (lectie == null)
            {
                return NotFound();
            }
            else
            {
                Lectie = lectie;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var lectie = await _context.Lectii.FindAsync(id);
            if (lectie != null)
            {
                Lectie = lectie;
                _context.Lectii.Remove(Lectie);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
