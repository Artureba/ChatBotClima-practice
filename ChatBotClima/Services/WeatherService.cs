using ChatBotClima.Models;
using System.Text.Json;

namespace ChatBotClima.Services
{
    public class WeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;

        public WeatherService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _config = config;
        }

        public async Task<WeatherInfo?> GetWeatherAsync(string city)
        {
            var apiKey = _config["OpenWeatherMap:ApiKey"];
            var BaseUrl = "https://api.openweathermap.org/data/2.5/weather";
            var url = $"{BaseUrl}?q={city}&appid={apiKey}&units=metric&lang=pt_br";

            try
            {
                var response = await _httpClient.GetAsync(url);
                if (!response.IsSuccessStatusCode) return null;

                var json = await response.Content.ReadAsStringAsync();
                var weatherResponse = JsonSerializer.Deserialize<WeatherApiResponse>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                return new WeatherInfo
                {
                    Temperature = weatherResponse.Main.Temp,
                    Description = weatherResponse.Weather[0].Description
                };
            }
            catch
            {
                return null;
            }
        }
    }
}
