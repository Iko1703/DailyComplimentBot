using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using System.IO;

namespace DailyComplimentBot
{
    public class DeepSeekService
    {
        private readonly string _apiKey;
        private readonly string _model;
        private readonly HttpClient _httpClient;
        private readonly ILogger<DeepSeekService> _logger;

        public DeepSeekService(ILogger<DeepSeekService> logger)
        {
            _logger = logger;
            _httpClient = new HttpClient();

            _apiKey = "";
            _model = "qwen/qwen3-30b-a3b:free";

            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
        }

        public async Task<string> GenerateCompliment(string prompt)
        {
            try
            {
                var request = new HttpRequestMessage(HttpMethod.Post, "https://openrouter.ai/api/v1/chat/completions");
                request.Headers.Add("Authorization", $"Bearer {_apiKey}");

                var requestData = new
                {
                    model = _model,
                    messages = new[] { new { role = "user", content = prompt } },
                    stream = true
                };

                request.Content = new StringContent(
                    JsonSerializer.Serialize(requestData),
                    Encoding.UTF8,
                    "application/json"
                );

                var response = await _httpClient.SendAsync(
                    request,
                    HttpCompletionOption.ResponseHeadersRead
                );

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError($"API Error: {response.StatusCode}");
                    return null;
                }

                var stream = await response.Content.ReadAsStreamAsync();
                var fullResponse = new StringBuilder();

                using (var reader = new StreamReader(stream))
                {
                    string line;
                    while ((line = await reader.ReadLineAsync()) != null)
                    {
                        if (string.IsNullOrWhiteSpace(line)) continue;
                        if (!line.StartsWith("data: ")) continue;

                        try
                        {
                            var json = line["data: ".Length..];
                            if (json == "[DONE]") continue;

                            using var doc = JsonDocument.Parse(json);
                            if (doc.RootElement.TryGetProperty("choices", out var choices) &&
                                choices.GetArrayLength() > 0)
                            {
                                if (choices[0].TryGetProperty("delta", out var delta) &&
                                    delta.TryGetProperty("content", out var content))
                                {
                                    var text = ProcessContent(content.GetString());
                                    fullResponse.Append(text);
                                }
                            }
                        }
                        catch (JsonException ex) { _logger.LogError(ex, "Error generating compliment"); /* Игнорируем ошибки парсинга */ }
                    }
                }

                return fullResponse.ToString();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating compliment");
                return null;
            }
        }

        private string ProcessContent(string content)
        {
            if (string.IsNullOrEmpty(content))
                return content;

            return content.Replace("<think>", "").Replace("</think>", "");
        }
    }
}