using ChatBotClima.Models;
using Microsoft.Recognizers.Definitions;
using System.Text.Json;

namespace ChatBotClima.Services
{
    public class NewsService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;

        public NewsService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _config = config;
        }

        public async Task<List<NewsArticle>> GetTopHeadlinesAsync(string topic)
        {
            var apiKey = _config["NewsApi:ApiKey"];
            var baseUrl = "https://newsapi.org/v2/everything";
            var encodedTopic = Uri.EscapeDataString(topic);
            var url = $"{baseUrl}?q={encodedTopic}&apiKey={apiKey}";

            try
            {
                var request = new HttpRequestMessage(HttpMethod.Get, url);
                request.Headers.Add("User-Agent", "ChatBotClima/1.0"); // 👈 Adicionado aqui

                var response = await _httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Erro HTTP {response.StatusCode}:\n{errorContent}");
                    return new List<NewsArticle>();
                }

                var json = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<NewsApiResponse>(
                    json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                return result.Articles
                    .Take(3)
                    .Select(a => new NewsArticle
                    {
                        Title = a.Title,
                        Url = a.Url
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro inesperado: {ex.Message}");
                return new List<NewsArticle>();
            }
        }

    }
}
