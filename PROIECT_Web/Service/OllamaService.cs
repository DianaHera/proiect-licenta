using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text;
using System.Threading.Tasks; // Asigură-te că ai acest namespace
using System; // Asigură-te că ai acest namespace

namespace FoodWorld.Services
{
    public class OllamaService
    {
        private readonly HttpClient _http;

        public OllamaService(HttpClient http)
        {
            _http = http;
            _http.Timeout = TimeSpan.FromMinutes(5);
        }

        public async Task<string> Generate(string prompt)
        {
            var body = new
            {
                model = "tinyllama", // sau ce model ai
                prompt = prompt,
                stream = false
            };

            var content = new StringContent(
                JsonSerializer.Serialize(body),
                Encoding.UTF8,
                "application/json"
            );

            var response = await _http.PostAsync("http://localhost:11434/api/generate", content);
            var json = await response.Content.ReadAsStringAsync();

            var parsed = JsonDocument.Parse(json);
            return parsed.RootElement.GetProperty("response").GetString();
        }
    }
}