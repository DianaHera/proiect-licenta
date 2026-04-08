using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using FoodWorld.Data;
using FoodWorld.Models;
using Microsoft.AspNetCore.Mvc;

namespace FoodWorld.Pages.ShoppingList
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

        public List<ShoppingItem> ShoppingItems { get; set; } = new();

        public async Task OnGetAsync()
        {
            var userId = _userManager.GetUserId(User);

            ShoppingItems = await _context.ShoppingItems
                .Where(s => s.UserId == userId)
                .OrderBy(s => s.Cumparat)
                .ThenBy(s => s.NumeIngredient)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostToggleAsync()
        {
            int id = int.Parse(Request.Form["Id"]);

            var item = await _context.ShoppingItems.FindAsync(id);

            if (item != null)
            {
                item.Cumparat = !item.Cumparat;
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostUpdateQuantityAsync()
        {
            int id = int.Parse(Request.Form["Id"]);
            int cantitate = int.Parse(Request.Form["Cantitate"]);

            var item = await _context.ShoppingItems.FindAsync(id);

            if (item != null)
            {
                item.Cantitate = cantitate;
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostClearCompletedAsync()
        {
            var userId = _userManager.GetUserId(User);

            var completedItems = await _context.ShoppingItems
                .Where(i => i.UserId == userId && i.Cumparat)
                .ToListAsync();

            _context.ShoppingItems.RemoveRange(completedItems);

            await _context.SaveChangesAsync();

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostClearAllAsync()
        {
            var userId = _userManager.GetUserId(User);

            var allItems = await _context.ShoppingItems
                .Where(i => i.UserId == userId)
                .ToListAsync();

            _context.ShoppingItems.RemoveRange(allItems);

            await _context.SaveChangesAsync();

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync()
        {
            int id = int.Parse(Request.Form["Id"]);

            var item = await _context.ShoppingItems.FindAsync(id);

            if (item != null)
            {
                _context.ShoppingItems.Remove(item);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }
    }
}