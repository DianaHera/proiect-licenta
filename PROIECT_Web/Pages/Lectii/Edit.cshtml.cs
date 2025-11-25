using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PROIECT_Web.Data;
using PROIECT_Web.Models;

namespace PROIECT_Web.Pages.Lectii
{
    [Authorize(Roles = "Admin")]

    public class EditModel : PageModel
    {
        private readonly PROIECT_Web.Data.PROIECT_WebContext _context;

        public EditModel(PROIECT_Web.Data.PROIECT_WebContext context)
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

            var lectie =  await _context.Lectii.FirstOrDefaultAsync(m => m.Id == id);
            if (lectie == null)
            {
                return NotFound();
            }
            Lectie = lectie;
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(Lectie).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!LectieExists(Lectie.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool LectieExists(int id)
        {
            return _context.Lectii.Any(e => e.Id == id);
        }
    }
}
