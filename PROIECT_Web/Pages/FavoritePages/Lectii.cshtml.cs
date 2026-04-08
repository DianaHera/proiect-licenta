using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using FoodWorld.Data;
using FoodWorld.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;


namespace FoodWorld.Pages.FavoritePages
{
    [Authorize]
    public class LectiiModel : PageModel
    {
        private readonly FoodWorldContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public LectiiModel(FoodWorldContext context, UserManager<ApplicationUser> userManager)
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
