using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FoodWorld.Data;
using FoodWorld.Models;
using FoodWorld.Services;
using System.Linq;

namespace FoodWorld.Pages
{
    public class IndexModel : PageModel
    {
        private readonly FoodWorldContext _context;
        private readonly IConfiguration _configuration;
        private readonly OllamaService _aiService;

        public IndexModel(
            FoodWorldContext context,
            IConfiguration configuration,
            OllamaService aiService)
        {
            _context = context;
            _configuration = configuration;
            _aiService = aiService;
        }

        [BindProperty]
        public string Ingrediente { get; set; }

        public List<Reteta> RecomandariRetete { get; set; } = new();

        public string? RaspunsAI { get; set; }

        public async Task<IActionResult> OnPostSugereazaRetete()
        {
            if (string.IsNullOrWhiteSpace(Ingrediente))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Te rog introdu ingrediente pentru a genera recomandări.");

                return Page();
            }

            var ingredienteList = Ingrediente
                .Split(',',
                    StringSplitOptions.RemoveEmptyEntries |
                    StringSplitOptions.TrimEntries)
                .Select(i => i.ToLower())
                .ToList();

            var toateRetetele = await _context.Retete.ToListAsync();

            RecomandariRetete = toateRetetele
                .Select(r => new
                {
                    Reteta = r,
                    Scor = ingredienteList.Count(i =>
                        r.Ingrediente != null &&
                        r.Ingrediente.ToLower().Contains(i))
                })
                .Where(x => x.Scor > 0)
                .OrderByDescending(x => x.Scor)
                .Take(5)
                .Select(x => x.Reteta)
                .ToList();

 

                            var prompt = $@"
                You are a cooking assistant.

                User ingredients:
                {Ingrediente}

                Recipes found in the database:

                {string.Join("\n\n",
                            RecomandariRetete.Select(r =>
                                $@"Title: {r.Titlu}
                Ingredients: {r.Ingrediente}
                Difficulty: {r.Dificultate}
                Duration: {r.DurataMinute} minutes"))}

                Recommend the best recipe you find in the data base for the user.
                If you find one that matches recommend that one, but don't write the whole recipe, just the title and a short description of why you think it's a good match.
                If you can't find one that matches all ingredients, recommend the one that matches the most.
                Mentiion an altertnative if you think it's relevant.
                

                Answer in English.
                Keep the answer under 4 sentences.
                ";

            try
            {
                RaspunsAI = await _aiService.Generate(prompt);
            }
            catch (Exception ex)
            {
                RaspunsAI = $"Eroare AI: {ex.Message}";
            }

            return Page();
        }

        public void OnGet()
        {
        }
    }
}