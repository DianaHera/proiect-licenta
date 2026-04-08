using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using FoodWorld.Data;
using FoodWorld.Models;
using Microsoft.AspNetCore.Authorization;
using DinkToPdf;
using DinkToPdf.Contracts;
using System.IO;
using System.Text.RegularExpressions;


namespace FoodWorld.Pages.Retete
{
    public class DetailsModel : PageModel
    {
        private readonly FoodWorldContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConverter _converter;

        public float MedieRating { get; set; }
        public int? RatingUtilizator { get; set; }
        public bool EsteFavorite { get; set; } = false;

        public Reteta Reteta { get; set; } = default!;
        public List<Comentariu> Comentarii { get; set; } = new();

        public DetailsModel(FoodWorldContext context, UserManager<ApplicationUser> userManager, IConverter converter)
        {
            _context = context;
            _userManager = userManager;
            _converter = converter;
        }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            var userId = _userManager.GetUserId(User);

            EsteFavorite = await _context.Favorite.AnyAsync(f =>
                f.UserId == userId && f.RetetaId == id);

            if (id == null)
                return NotFound();

            Reteta = await _context.Retete
                .Include(r => r.ReteteCategorii)
                .ThenInclude(rc => rc.Categorie)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (Reteta == null)
                return NotFound();

            MedieRating = await _context.Ratinguri
                .Where(r => r.RetetaId == id)
                .AverageAsync(r => (float?)r.Valoare) ?? 0;

            RatingUtilizator = await _context.Ratinguri
                .Where(r => r.RetetaId == id && r.UserId == userId)
                .Select(r => (int?)r.Valoare)
                .FirstOrDefaultAsync();

            Comentarii = await _context.Comentarii
                .Where(c => c.RetetaId == id)
                .OrderByDescending(c => c.Data)
                .ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var content = Request.Form["Continut"];
            var retetaId = int.Parse(Request.Form["RetetaId"]);

            if (string.IsNullOrWhiteSpace(content))
                return RedirectToPage(new { id = retetaId });

            var user = await _userManager.GetUserAsync(User);

            var comentariu = new Comentariu
            {
                Continut = content,
                RetetaId = retetaId,
                Data = DateTime.Now,
                UserId = user?.Id,
                UserName = user?.UserName
            };

            _context.Comentarii.Add(comentariu);
            await _context.SaveChangesAsync();

            return RedirectToPage(new { id = retetaId });
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> OnPostDeleteComentariuAsync(int id)
        {
            var comentariu = await _context.Comentarii.FindAsync(id);

            if (comentariu != null)
            {
                _context.Comentarii.Remove(comentariu);
                await _context.SaveChangesAsync();
            }

            int? retetaId = comentariu?.RetetaId;
            int? lectieId = comentariu?.LectieId;

            if (retetaId != null)
                return RedirectToPage(new { id = retetaId });

            if (lectieId != null)
                return RedirectToPage(new { id = lectieId });

            return RedirectToPage("./Index");
        }

        [Authorize]
        public async Task<IActionResult> OnPostToggleFavoriteAsync()
        {
            var userId = _userManager.GetUserId(User);
            int id = int.Parse(Request.Form["Id"]);

            var existing = await _context.Favorite
                .FirstOrDefaultAsync(f => f.UserId == userId && f.RetetaId == id);

            if (existing != null)
                _context.Favorite.Remove(existing);
            else
            {
                _context.Favorite.Add(new Favorite
                {
                    UserId = userId,
                    RetetaId = id
                });
            }

            await _context.SaveChangesAsync();
            return RedirectToPage(new { id = id });
        }

        [Authorize]
        public async Task<IActionResult> OnPostRatingAsync()
        {
            var userId = _userManager.GetUserId(User);
            int id = int.Parse(Request.Form["Id"]);
            int valoare = int.Parse(Request.Form["Valoare"]);

            var existing = await _context.Ratinguri
                .FirstOrDefaultAsync(r => r.UserId == userId && r.RetetaId == id);

            if (existing != null)
                existing.Valoare = valoare;
            else
            {
                _context.Ratinguri.Add(new Rating
                {
                    UserId = userId,
                    RetetaId = id,
                    Valoare = valoare
                });
            }

            await _context.SaveChangesAsync();
            return RedirectToPage(new { id });
        }

        public async Task<IActionResult> OnGetExportPdfAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var reteta = await _context.Retete
                .Include(r => r.ReteteCategorii)
                .ThenInclude(rc => rc.Categorie)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (reteta == null)
                return NotFound();

            var htmlContent = $@"
<!doctype html>
<html>
<head>
<meta charset=""utf-8"">
<style>
body {{ font-family: Arial, sans-serif; }}
h1 {{ margin-bottom: 10px; }}
.info {{ margin-bottom: 20px; color:#555; }}
h3 {{ margin-top: 20px; }}
p {{ line-height: 1.4; }}
</style>
</head>

<body>

<h1>{reteta.Titlu}</h1>

<div class=""info"">
<strong>Durata:</strong> {reteta.DurataMinute} minute<br>
<strong>Dificultate:</strong> {reteta.Dificultate}<br>
<strong>Data publicării:</strong> {reteta.DataPublicare:dd.MM.yyyy}
</div>

<h3>Ingrediente</h3>
<p>{reteta.Ingrediente}</p>

<h3>Instrucțiuni</h3>
<p>{reteta.Instructiuni}</p>

</body>
</html>";

            var doc = new HtmlToPdfDocument()
            {
                GlobalSettings = {
                    PaperSize = PaperKind.A4,
                    Orientation = Orientation.Portrait
                },
                Objects = {
                    new ObjectSettings() {
                        HtmlContent = htmlContent,
                        WebSettings = { DefaultEncoding = "utf-8" }
                    }
                }
            };

            var pdf = _converter.Convert(doc);

            var safeTitle = string.Concat(reteta.Titlu.Split(Path.GetInvalidFileNameChars()));

            return File(pdf, "application/pdf", $"Reteta-{safeTitle}.pdf");
        }

        [Authorize]
        public async Task<IActionResult> OnPostAddShoppingListAsync()
        {
            var userId = _userManager.GetUserId(User);
            int id = int.Parse(Request.Form["Id"]);

            var reteta = await _context.Retete
                .FirstOrDefaultAsync(r => r.Id == id);

            if (reteta == null)
                return RedirectToPage();

            var ingrediente = reteta.Ingrediente.Split('\n');

            foreach (var ingredient in ingrediente)
            {
                var text = ingredient.Trim();

                if (string.IsNullOrWhiteSpace(text))
                    continue;

                var match = Regex.Match(text, @"(\d+)\s*([a-zA-Z]*)\s*(.*)");

                int cantitate = 1;
                string unitate = "";
                string numeIngredient = text.ToLower();

                if (match.Success)
                {
                    int.TryParse(match.Groups[1].Value, out cantitate);
                    unitate = match.Groups[2].Value.Trim();
                    numeIngredient = match.Groups[3].Value.Trim().ToLower();
                }

                var existent = await _context.ShoppingItems
                    .FirstOrDefaultAsync(s =>
                        s.UserId == userId &&
                        s.NumeIngredient == numeIngredient &&
                        s.Unitate == unitate);

                if (existent != null)
                {
                    existent.Cantitate += cantitate;
                }
                else
                {
                    _context.ShoppingItems.Add(new ShoppingItem
                    {
                        Cantitate = cantitate,
                        Unitate = unitate,
                        NumeIngredient = numeIngredient,
                        UserId = userId
                    });
                }
            }

            await _context.SaveChangesAsync();

            return RedirectToPage(new { id = id });
        }
    }
}