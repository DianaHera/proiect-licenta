using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using FoodWorld.Data;
using FoodWorld.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace FoodWorld.Pages.Retete
{
    [Authorize] // orice utilizator autentificat poate crea rețete
    public class CreateModel : PageModel
    {
        private readonly FoodWorldContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CreateModel(FoodWorldContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public MultiSelectList CategoriiDisponibile { get; set; } = default!;

        [BindProperty]
        public List<SelectListItem> ToateCategoriile { get; set; } = new();

        [BindProperty]
        public List<int> CategoriiSelectate { get; set; } = new();

        [BindProperty]
        public Reteta Reteta { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync()
        {
            var categorii = await _context.Categorii.ToListAsync();

            CategoriiDisponibile = new MultiSelectList(categorii, "Id", "Nume");

            ToateCategoriile = categorii
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Nume
                }).ToList();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                var categorii = await _context.Categorii.ToListAsync();

                CategoriiDisponibile = new MultiSelectList(categorii, "Id", "Nume");

                ToateCategoriile = categorii
                    .Select(c => new SelectListItem
                    {
                        Value = c.Id.ToString(),
                        Text = c.Nume
                    }).ToList();

                return Page();
            }

            // validare pentru noile câmpuri
            if (Reteta.DurataMinute <= 0)
            {
                ModelState.AddModelError("Reteta.DurataMinute", "Durata trebuie să fie mai mare decât 0.");
                return await OnGetAsync();
            }

            // legăm rețeta de utilizatorul curent
            var userId = _userManager.GetUserId(User);
            Reteta.UserId = userId;

            // setăm data creării
            Reteta.DataPublicare = DateTime.Now;

            // adăugăm categoriile selectate
            Reteta.ReteteCategorii = new List<RetetaCategorie>();

            foreach (var categorieId in CategoriiSelectate)
            {
                Reteta.ReteteCategorii.Add(new RetetaCategorie
                {
                    Reteta = Reteta,
                    CategorieId = categorieId
                });
            }

            _context.Retete.Add(Reteta);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}