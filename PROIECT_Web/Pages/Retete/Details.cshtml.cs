using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using PROIECT_Web.Data;
using PROIECT_Web.Models;
using Microsoft.AspNetCore.Authorization;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.CodeAnalysis.RulesetToEditorconfig;

namespace PROIECT_Web.Pages.Retete
{
    public class DetailsModel : PageModel
    {
        private readonly PROIECT_WebContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        public float MedieRating { get; set; }
        public int? RatingUtilizator { get; set; }
        public bool EsteFavorite { get; set; } = false;
        private readonly IConverter _converter;


        public DetailsModel(PROIECT_WebContext context, UserManager<IdentityUser> userManager, IConverter converter)
        {
            _context = context;
            _userManager = userManager;
            _converter = converter;
        }

        public Reteta Reteta { get; set; } = default!;
        public List<Comentariu> Comentarii { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            var userId = _userManager.GetUserId(User);

            EsteFavorite = await _context.Favorite.AnyAsync(f =>
                f.UserId == userId && f.RetetaId == id); 

            if (id == null)
                return NotFound();

            Reteta = await _context.Retete.FirstOrDefaultAsync(m => m.Id == id);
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

            // Aflăm dacă suntem în pagina unei rețete sau lecții
            int? retetaId = comentariu?.RetetaId;
            int? lectieId = comentariu?.LectieId;

            if (retetaId != null)
                return RedirectToPage(new { id = retetaId });
            else if (lectieId != null)
                return RedirectToPage(new { id = lectieId });

            return RedirectToPage("./Index");
        }
        [Authorize]
        public async Task<IActionResult> OnPostToggleFavoriteAsync()
        {
            var userId = _userManager.GetUserId(User);
            int id = int.Parse(Request.Form["Id"]);

            var existing = await _context.Favorite
                .FirstOrDefaultAsync(f => f.UserId == userId && f.RetetaId == id); // sau LectieId

            if (existing != null)
            {
                _context.Favorite.Remove(existing);
            }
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
                _context.Ratinguri.Add(new Rating { UserId = userId, RetetaId = id, Valoare = valoare });

            await _context.SaveChangesAsync();
            return RedirectToPage(new { id });
        }
        public async Task<IActionResult> OnGetExportPdfAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var reteta = await _context.Retete.FirstOrDefaultAsync(r => r.Id == id);
            if (reteta == null)
                return NotFound();

            var htmlContent = $@"
                <h1>{reteta.Titlu}</h1>
                <p><strong>Ingrediente:</strong> {reteta.Ingrediente}</p>
                <p><strong>Instrucțiuni:</strong> {reteta.Instructiuni}</p>
                <p><em>Data publicării: {reteta.DataPublicare:dd.MM.yyyy}</em></p>";

            var doc = new HtmlToPdfDocument()
            {
                GlobalSettings = {
            PaperSize = PaperKind.A4,
            Orientation = Orientation.Portrait,
            },
                Objects = {
            new ObjectSettings() {
                HtmlContent = htmlContent,
                WebSettings = { DefaultEncoding = "utf-8" }
            }
            }
            };

            var pdf = _converter.Convert(doc);

            return File(pdf, "application/pdf", $"Reteta-{reteta.Titlu}.pdf");
        }

    }
}
