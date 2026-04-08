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
    public class ReteteModel : PageModel
    {
        private readonly FoodWorldContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReteteModel(
            FoodWorldContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public List<Reteta> Retete { get; set; } = new();

        public async Task OnGetAsync()
        {
            var userId = _userManager.GetUserId(User);

            Retete = await _context.Favorite
                .Where(f => f.UserId == userId && f.RetetaId != null)
                .Include(f => f.Reteta)
                .Select(f => f.Reteta!)
                .ToListAsync();
        }
    }
}
