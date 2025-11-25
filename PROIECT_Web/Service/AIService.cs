using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text;
using System.Threading.Tasks; // Asigură-te că ai acest namespace
using System; // Asigură-te că ai acest namespace

namespace PROIECT_Web.Service // Asigură-te că namespace-ul corespunde structurii tale
{
    public class AIService
    {
        // Recomandare: Pentru aplicații de producție, folosește IHttpClientFactory.
        // Pentru acest proiect, un HttpClient inițializat o singură dată este suficient,
        // dar fii conștient de limitări în scenarii cu trafic foarte mare.
        private readonly HttpClient _httpClient;
        private const string OllamaApiUrl = "http://localhost:11434/api/generate";
        private const string OllamaModel = "llama3.2"; // Asigură-te că acesta este modelul tău activ în Ollama

        public AIService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<string> SugereazaReteteAsync(string ingrediente)
        {
            if (string.IsNullOrWhiteSpace(ingrediente))
            {
                return "Te rog introdu ingrediente pentru a genera rețete.";
            }

            // Prompt îmbunătățit pentru un răspuns mai structurat și mai ușor de parsat.
            // Am cerut rețetele numerotate și cu o structură clară.
            var prompt = $"Generează 3 rețete de gătit simple și populare care utilizează ingredientele: {ingrediente}. Pentru fiecare rețetă, include un titlu, o listă scurtă de ingrediente necesare (pe lângă cele specificate), și instrucțiuni sumare, numerotate. Separa clar fiecare rețetă una de alta.";

            var requestBody = new
            {
                model = OllamaModel,
                prompt = prompt,
                stream = false, // Vrem un răspuns complet, nu streamat
                temperature = 0.7, // O valoare între 0.0 și 1.0; 0.7 oferă un echilibru bun între creativitate și coerență
                // TopK, TopP, NumPredict etc. pot fi adăugate aici pentru control fin
            };

            try
            {
                // Serializăm cererea într-un StringContent pentru a trimite JSON
                var jsonRequest = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

                // Trimitem cererea POST către API-ul Ollama
                var response = await _httpClient.PostAsync(OllamaApiUrl, content);

                // Verificăm dacă răspunsul HTTP este un succes
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Eroare HTTP de la Ollama: {response.StatusCode} - {errorContent}");
                    return $"Eroare la interogarea Ollama. Status: {response.StatusCode}. Detalii: {errorContent}";
                }

                // Citim întregul conținut al răspunsului ca string
                var responseJsonString = await response.Content.ReadAsStringAsync();

                // Deserializăm răspunsul JSON pentru a extrage proprietatea 'response'
                using (JsonDocument document = JsonDocument.Parse(responseJsonString))
                {
                    if (document.RootElement.TryGetProperty("response", out JsonElement responseElement))
                    {
                        var generatedText = responseElement.GetString();
                        return generatedText ?? "Nu s-a putut extrage răspunsul de la AI.";
                    }
                    else
                    {
                        Console.WriteLine($"Răspuns Ollama nu conține proprietatea 'response': {responseJsonString}");
                        return "Format neașteptat al răspunsului de la AI. Nu s-a găsit proprietatea 'response'.";
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Excepție HttpRequest la apelul Ollama: {ex.Message}");
                return $"Eroare de rețea la conectarea la Ollama: {ex.Message}. Asigură-te că Ollama rulează și modelul '{OllamaModel}' este încărcat.";
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Excepție Json la parsarea răspunsului Ollama: {ex.Message}");
                return $"Eroare la parsarea răspunsului JSON de la Ollama: {ex.Message}. Răspunsul primit este invalid.";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Excepție generală în AIService: {ex.Message}");
                return $"A apărut o eroare neașteptată în serviciul AI: {ex.Message}";
            }
        }
    }
}