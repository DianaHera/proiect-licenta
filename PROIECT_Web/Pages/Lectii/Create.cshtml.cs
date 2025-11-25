using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using PROIECT_Web.Data;
using PROIECT_Web.Models;

namespace PROIECT_Web.Pages.Lectii
{
    [Authorize(Roles = "Admin")]

    public class CreateModel : PageModel
    {
        private readonly PROIECT_Web.Data.PROIECT_WebContext _context;

        public CreateModel(PROIECT_Web.Data.PROIECT_WebContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Lectie Lectie { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Lectii.Add(Lectie);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
