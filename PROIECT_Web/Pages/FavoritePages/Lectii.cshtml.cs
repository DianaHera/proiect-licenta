using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PROIECT_Web.Data;
using PROIECT_Web.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;


namespace PROIECT_Web.Pages.FavoritePages
{
    [Authorize]
    public class LectiiModel : PageModel
    {
        private readonly PROIECT_WebContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public LectiiModel(PROIECT_WebContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public List<Lectie> Lectii { get; set; } = new();

        public async Task OnGetAsync()
        {
            var userId = _userManager.GetUserId(User);
            Lectii = await _context.Favorite
                .Where(f => f.UserId == userId && f.LectieId != null)
                .Include(f => f.Lectie)
                .Select(f => f.Lectie!)
                .ToListAsync();
        }
    }
}
