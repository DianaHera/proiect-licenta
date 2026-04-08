using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FoodWorld.Data;
using FoodWorld.Models;

namespace FoodWorld.Pages.Users
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly FoodWorldContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public IndexModel(FoodWorldContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        public IList<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();
        public HashSet<string> FollowingIds { get; set; } = new();

        public async Task OnGetAsync()
        {
            var currentUserId = _userManager.GetUserId(User);

            var query = _userManager.Users
                .Where(u => u.Id != currentUserId); // nu ne listãm pe noi

            if (!string.IsNullOrWhiteSpace(SearchTerm))
            {
                query = query.Where(u =>
                    (u.DisplayName != null && u.DisplayName.Contains(SearchTerm)) ||
                    (u.UserName != null && u.UserName.Contains(SearchTerm)) ||
                    (u.Email != null && u.Email.Contains(SearchTerm)));
            }

            Users = await query
                .OrderBy(u => u.DisplayName ?? u.Email)
                .ToListAsync();

            FollowingIds = _context.Follows
                .Where(f => f.FollowerId == currentUserId)
                .Select(f => f.FolloweeId)
                .ToHashSet();
        }

        public async Task<IActionResult> OnPostFollowAsync(string userId)
        {
            var currentUserId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId) || userId == currentUserId)
                return RedirectToPage(new { SearchTerm });

            var existing = await _context.Follows.FindAsync(currentUserId, userId);
            if (existing == null)
            {
                _context.Follows.Add(new Follow
                {
                    FollowerId = currentUserId,
                    FolloweeId = userId
                });
                await _context.SaveChangesAsync();
            }

            return RedirectToPage(new { SearchTerm });
        }

        public async Task<IActionResult> OnPostUnfollowAsync(string userId)
        {
            var currentUserId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId) || userId == currentUserId)
                return RedirectToPage(new { SearchTerm });

            var existing = await _context.Follows.FindAsync(currentUserId, userId);
            if (existing != null)
            {
                _context.Follows.Remove(existing);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage(new { SearchTerm });
        }
    }
}
