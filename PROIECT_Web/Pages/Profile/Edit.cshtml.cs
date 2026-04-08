using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FoodWorld.Models;

namespace FoodWorld.Pages.Profile
{
    [Authorize]
    public class EditModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _env;

        public EditModel(UserManager<ApplicationUser> userManager, IWebHostEnvironment env)
        {
            _userManager = userManager;
            _env = env;
        }

        [BindProperty]
        public InputModel Input { get; set; } = default!;

        public class InputModel
        {
            public string? DisplayName { get; set; }
            public string? Bio { get; set; }

            public IFormFile? ProfileImage { get; set; }
        }

        public string? CurrentProfileImagePath { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            Input = new InputModel
            {
                DisplayName = user.DisplayName,
                Bio = user.Bio
            };

            CurrentProfileImagePath = user.ProfileImagePath;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            if (!ModelState.IsValid)
            {
                CurrentProfileImagePath = user.ProfileImagePath;
                return Page();
            }

            user.DisplayName = Input.DisplayName;
            user.Bio = Input.Bio;

            // dacă a fost încărcată o nouă poză
            if (Input.ProfileImage != null && Input.ProfileImage.Length > 0)
            {
                // folderul fizic: wwwroot/images/profiles
                var uploadsFolder = Path.Combine(_env.WebRootPath, "images", "profiles");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                // nume unic de fișier
                var fileName = $"{user.Id}_{Path.GetRandomFileName()}{Path.GetExtension(Input.ProfileImage.FileName)}";
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = System.IO.File.Create(filePath))
                {
                    await Input.ProfileImage.CopyToAsync(stream);
                }

                // cale relativă pentru a o folosi în <img src="">
                user.ProfileImagePath = $"/images/profiles/{fileName}";
            }

            await _userManager.UpdateAsync(user);

            return RedirectToPage("/Profile/Index");
        }
    }
}
