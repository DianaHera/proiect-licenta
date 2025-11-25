using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PROIECT_Web.Data;
using PROIECT_Web.Models;
using PROIECT_Web.Service; // Asigurã-te cã ai acces la namespace-ul AIService
using System.Collections.Generic; // Asigurã-te cã ai acest namespace
using System.Linq; // Asigurã-te cã ai acest namespace
using System.Threading.Tasks; // Asigurã-te cã ai acest namespace

namespace PROIECT_Web.Pages
{
    public class IndexModel : PageModel
    {
        private readonly PROIECT_WebContext _context;
        private readonly IConfiguration _configuration; // Pãstreazã dacã ai nevoie de el
        private readonly AIService _aiService; // Serviciul AI injectat

        // Constructorul prime?te acum AIService prin injec?ie de dependen?e
        public IndexModel(PROIECT_WebContext context, IConfiguration configuration, AIService aiService)
        {
            _context = context;
            _configuration = configuration;
            _aiService = aiService; // Asignãm instan?a serviciului AI
        }

        [BindProperty]
        public string? Ingrediente { get; set; }

        public List<Reteta> RecomandariRetete { get; set; } = new();

        // Am schimbat RaspunsAI din List<string> în string pentru cã AIService returneazã un singur string.
        // Apoi, în HTML, va trebui sã afi?ezi acest string brut, sau sã îl parsezi client-side.
        // Dacã vrei sã-l parsezi server-side, va trebui sã adaptezi logica aici.
        public string RaspunsAI { get; set; } = string.Empty;

        public async Task<IActionResult> OnPostSugereazaRetete()
        {
            if (string.IsNullOrWhiteSpace(Ingrediente))
            {
                ModelState.AddModelError(string.Empty, "Te rog introdu ingrediente pentru a genera re?ete.");
                return Page();
            }

            // Logica existentã pentru recomandãri din baza de date
            var ingredienteList = Ingrediente
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(i => i.ToLower())
                .ToList();

            var toateRetetele = await _context.Retete.ToListAsync();

            RecomandariRetete = toateRetetele
                .Select(r => new
                {
                    Reteta = r,
                    Scor = ingredienteList.Count(i =>
                        r.Ingrediente?.ToLower().Contains(i) == true)
                })
                .Where(x => x.Scor > 0)
                .OrderByDescending(x => x.Scor)
                .Take(3)
                .Select(x => x.Reteta)
                .ToList();

            // Aici apelãm serviciul AI pentru sugestii
            RaspunsAI = await _aiService.SugereazaReteteAsync(Ingrediente);

            // Dacã vrei sã transformi RaspunsAI într-o List<string> pe server-side
            // po?i face a?a, presupunând cã AI-ul le separã prin linii noi:
            // public List<string> RaspunsAIList { get; set; } = new();
            // RaspunsAIList = RaspunsAI.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
            //                            .ToList();
            // Apoi în Razor, iterezi prin RaspunsAIList.

            return Page();
        }

        public void OnGet()
        {
            // Metoda OnGet se executã la prima încãrcare a paginii
        }
    }
}