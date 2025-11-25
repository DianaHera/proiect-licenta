using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PROIECT_Web.Data;
using PROIECT_Web.Models;
using Microsoft.AspNetCore.Authorization; // ← adăugat

namespace PROIECT_Web.Pages.Retete
{
    [Authorize(Roles = "Admin")] // ← adăugat
    public class DeleteModel : PageModel
    {
        private readonly PROIECT_WebContext _context;

        public DeleteModel(PROIECT_WebContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Reteta Reteta { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reteta = await _context.Retete.FirstOrDefaultAsync(m => m.Id == id);

            if (reteta == null)
            {
                return NotFound();
            }
            else
            {
                Reteta = reteta;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reteta = await _context.Retete.FindAsync(id);
            if (reteta != null)
            {
                Reteta = reteta;
                _context.Retete.Remove(Reteta);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
