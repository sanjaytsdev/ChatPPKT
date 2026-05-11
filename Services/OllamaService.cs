using ChatPPKT.Models;
using System.Text;
using System.Text.Json;

namespace ChatPPKT.Services
{
    public class OllamaService
    {
        private readonly HttpClient _http;

        public OllamaService(HttpClient http)
        {
            _http = http;
        }

        public async Task<ChatResponse> AskAsync(ChatRequest request)
        {
            var messages = new List<ChatMessages>
    {
        new ChatMessages
        {
            Role = "system",
            Content = "Only greet with 'Hi, I am RoboAI.' if the user greets you first. Otherwise, do not include any greeting."        
        },
        new ChatMessages
        {
            Role = "user",
            Content = request.Message
        }
    };

            var ollamaRequest = new
            {
                model = "mistral",
                messages = messages,
                stream = false
            };

            var json = JsonSerializer.Serialize(ollamaRequest);

            var response = await _http.PostAsync(
                "https://smog-blustery-maternal.ngrok-free.dev/api/chat",
                new StringContent(json, Encoding.UTF8, "application/json")
            );

            var result = await response.Content.ReadAsStringAsync();

            Console.WriteLine("OLLAMA RAW RESPONSE:");

            using var doc = JsonDocument.Parse(result);

            // ❌ Handle API error response safely
            if (doc.RootElement.TryGetProperty("error", out var errorElement))
            {
                throw new Exception("Ollama error: " + errorElement.GetString());
            }

            // ❌ Safely extract message.content
            if (!doc.RootElement.TryGetProperty("message", out var messageElement) ||
                !messageElement.TryGetProperty("content", out var contentElement))
            {
                throw new Exception("Invalid Ollama response format: " + result);
            }

            var reply = contentElement.GetString();

            return new ChatResponse
            {
                Reply = reply ?? "No response from model."
            };
        }
    }
}
