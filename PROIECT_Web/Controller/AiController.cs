using Microsoft.AspNetCore.Mvc;
using FoodWorld.Models;
using FoodWorld.Services;

namespace FoodWorld.Controllers
{
    [ApiController]
    [Route("api/ai")]
    public class AiController : ControllerBase
    {
        private readonly OllamaService _aiService;

        public AiController(OllamaService aiService)
        {
            _aiService = aiService;
        }

        [HttpPost("chat")]
        public async Task<IActionResult> Chat([FromBody] ChatRequest request)
        {
            var prompt = BuildPrompt(request.Messages);

            var response = await _aiService.Generate(prompt);

            return Ok(response);
        }

        private string BuildPrompt(List<Message> messages)
        {
            var system = @"
You are a cooking assistant.

Be simple and clear.

User gives ingredients.
You respond with ONLY 2 simple recipes.

Each recipe must include:
- name
- ingredients
- instructions

Keep it very simple.
";

            var prompt = system + "\n";

            foreach (var msg in messages)
            {
                prompt += $"{msg.Role}: {msg.Content}\n";
            }

            return prompt;
        }
    }
}