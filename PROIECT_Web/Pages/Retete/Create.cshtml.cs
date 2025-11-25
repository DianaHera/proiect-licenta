using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using PROIECT_Web.Data;
using PROIECT_Web.Models;
using Microsoft.AspNetCore.Authorization; // ← deja adăugat
using Microsoft.EntityFrameworkCore;


namespace PROIECT_Web.Pages.Retete
{
    [Authorize(Roles = "Admin")] // ← adăugat aici
    public class CreateModel : PageModel
    {
        public MultiSelectList CategoriiDisponibile { get; set; } = default!;

        [BindProperty]
        public List<SelectListItem> ToateCategoriile { get; set; } = new(); // pentru afișare
        [BindProperty]
        public List<int> CategoriiSelectate { get; set; } = new(); // pentru preluare


        private readonly PROIECT_WebContext _context;

        public CreateModel(PROIECT_WebContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            CategoriiDisponibile = new MultiSelectList(await _context.Categorii.ToListAsync(), "Id", "Nume");

            ToateCategoriile = await _context.Categorii
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Nume
                }).ToListAsync();

            return Page();
        }


        [BindProperty]
        public Reteta Reteta { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            // Adaugă categoriile selectate la rețetă
            Reteta.ReteteCategorii = new List<RetetaCategorie>();

            foreach (var categorieId in CategoriiSelectate)
            {
                Reteta.ReteteCategorii.Add(new RetetaCategorie
                {
                    Reteta = Reteta,
                    CategorieId = categorieId
                });
            }


            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Retete.Add(Reteta);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
