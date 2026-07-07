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
using Microsoft.Extensions.Hosting;

namespace FoodWorld.Pages.Retete
{
    [Authorize] // orice utilizator autentificat poate crea rețete
    public class CreateModel : PageModel
    {
        private readonly FoodWorldContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _environment;

        public CreateModel(
            FoodWorldContext context,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment environment)
        {
            _context = context;
            _userManager = userManager;
            _environment = environment;
        }

        public MultiSelectList CategoriiDisponibile { get; set; } = default!;

        [BindProperty]
        public List<SelectListItem> ToateCategoriile { get; set; } = new();

        [BindProperty]
        public List<int> CategoriiSelectate { get; set; } = new();

        [BindProperty]
        public Reteta Reteta { get; set; } = default!;

        [BindProperty]
        public IFormFile? ImagineFisier { get; set; }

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

            if (ImagineFisier != null)
            {
                var uploadsFolder = Path.Combine(
                    _environment.WebRootPath,
                    "uploads",
                    "retete");

                Directory.CreateDirectory(uploadsFolder);

                var fileName =
                    Guid.NewGuid() +
                    Path.GetExtension(ImagineFisier.FileName);

                var filePath =
                    Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(
                    filePath,
                    FileMode.Create))
                {
                    await ImagineFisier.CopyToAsync(stream);
                }

                Reteta.ImagineUrl =
                    "/uploads/retete/" + fileName;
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