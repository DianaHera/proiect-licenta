using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FoodWorld.Data;
using FoodWorld.Models;
using Microsoft.AspNetCore.Identity;

namespace FoodWorld.Pages.Lectii
{
    // Orice utilizator autentificat poate crea lecții
    [Authorize]
    public class CreateModel : PageModel
    {
        private readonly FoodWorldContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CreateModel(FoodWorldContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [BindProperty]
        public Lectie Lectie { get; set; } = default!;

        public IActionResult OnGet()
        {
            return Page();
        }

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Legăm lecția de utilizatorul curent
            var userId = _userManager.GetUserId(User); // id-ul ApplicationUser
            Lectie.UserId = userId;

            _context.Lectii.Add(Lectie);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
