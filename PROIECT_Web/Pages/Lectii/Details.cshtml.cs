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

namespace PROIECT_Web.Pages.Lectii
{
    public class DetailsModel : PageModel
    {
        private readonly PROIECT_WebContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        public float MedieRating { get; set; }
        public int? RatingUtilizator { get; set; }
        public bool EsteFavorite { get; set; } = false;

        public DetailsModel(PROIECT_WebContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public Lectie Lectie { get; set; } = default!;
        public List<Comentariu> Comentarii { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            Lectie = await _context.Lectii.FirstOrDefaultAsync(m => m.Id == id);
            if (Lectie == null)
                return NotFound();

            var userId = _userManager.GetUserId(User);

            EsteFavorite = await _context.Favorite.AnyAsync(f =>
                f.UserId == userId && f.LectieId == id);

            MedieRating = await _context.Ratinguri
                .Where(r => r.LectieId == id)
                .AverageAsync(r => (float?)r.Valoare) ?? 0;

            RatingUtilizator = await _context.Ratinguri
                .Where(r => r.LectieId == id && r.UserId == userId)
                .Select(r => (int?)r.Valoare)
                .FirstOrDefaultAsync();

            Comentarii = await _context.Comentarii
                .Where(c => c.LectieId == id)
                .OrderByDescending(c => c.Data)
                .ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var content = Request.Form["Continut"];
            int? lectieId = int.TryParse(Request.Form["LectieId"], out var lId) ? lId : (int?)null;

            if (lectieId == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(content))
                return RedirectToPage(new { id = lectieId });

            var user = await _userManager.GetUserAsync(User);

            var comentariu = new Comentariu
            {
                Continut = content,
                LectieId = lectieId, 
                Data = DateTime.Now,
                UserId = user?.Id,
                UserName = user?.UserName
            };

            _context.Comentarii.Add(comentariu);
            await _context.SaveChangesAsync();

            return RedirectToPage(new { id = lectieId });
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
                .FirstOrDefaultAsync(f => f.UserId == userId && f.LectieId == id);

            if (existing != null)
            {
                _context.Favorite.Remove(existing);
            }
            else
            {
                _context.Favorite.Add(new Favorite
                {
                    UserId = userId,
                    LectieId = id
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
                .FirstOrDefaultAsync(r => r.UserId == userId && r.LectieId == id);

            if (existing != null)
                existing.Valoare = valoare;
            else
                _context.Ratinguri.Add(new Rating { UserId = userId, LectieId = id, Valoare = valoare });

            await _context.SaveChangesAsync();
            return RedirectToPage(new { id });
        }
    }
}
