using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FoodWorld.Data;
using FoodWorld.Models;

namespace FoodWorld.Pages.Profile
{
    [Authorize] // doar utilizatori logați
    public class IndexModel : PageModel
    {
        private readonly FoodWorldContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public IndexModel(FoodWorldContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public ApplicationUser CurrentUser { get; set; } = default!;
        public IList<Reteta> Retete { get; set; } = new List<Reteta>();
        public IList<Lectie> Lectii { get; set; } = new List<Lectie>();

        public async Task OnGetAsync()
        {
            var userId = _userManager.GetUserId(User);

            // userul ar trebui să fie logat datorită [Authorize], dar verificăm totuși
            CurrentUser = await _userManager.FindByIdAsync(userId);

            Retete = await _context.Retete
                .Where(r => r.UserId == userId)
                .Include(r => r.ReteteCategorii)
                    .ThenInclude(rc => rc.Categorie)
                .ToListAsync();

            Lectii = await _context.Lectii
                .Where(l => l.UserId == userId)
                .ToListAsync();
        }
    }
}
