using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using FoodWorld.Data;
using FoodWorld.Models;

namespace FoodWorld.Pages.Retete
{
    public class EditModel : PageModel
    {
        private readonly FoodWorldContext _context;

        public EditModel(FoodWorldContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Reteta Reteta { get; set; }

        [BindProperty]
        public List<int> CategoriiSelectate { get; set; } = new();

        public List<SelectListItem> ToateCategoriile { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            Reteta = await _context.Retete
                .Include(r => r.ReteteCategorii)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (Reteta == null)
                return NotFound();

            var categorii = await _context.Categorii.ToListAsync();

            ToateCategoriile = categorii.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Nume
            }).ToList();

            CategoriiSelectate = Reteta.ReteteCategorii
                .Select(rc => rc.CategorieId)
                .ToList();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var retetaDinDb = await _context.Retete
                .Include(r => r.ReteteCategorii)
                .FirstOrDefaultAsync(r => r.Id == Reteta.Id);

            if (retetaDinDb == null)
                return NotFound();

            retetaDinDb.Titlu = Reteta.Titlu;
            retetaDinDb.Ingrediente = Reteta.Ingrediente;
            retetaDinDb.Instructiuni = Reteta.Instructiuni;
            retetaDinDb.DurataMinute = Reteta.DurataMinute;
            retetaDinDb.Dificultate = Reteta.Dificultate;
            retetaDinDb.Portii = Reteta.Portii;
            retetaDinDb.DataPublicare = Reteta.DataPublicare;

            // resetăm categoriile
            retetaDinDb.ReteteCategorii.Clear();

            foreach (var categorieId in CategoriiSelectate)
            {
                retetaDinDb.ReteteCategorii.Add(new RetetaCategorie
                {
                    RetetaId = retetaDinDb.Id,
                    CategorieId = categorieId
                });
            }

            await _context.SaveChangesAsync();

            return RedirectToPage("./Details", new { id = retetaDinDb.Id });
        }
    }
}