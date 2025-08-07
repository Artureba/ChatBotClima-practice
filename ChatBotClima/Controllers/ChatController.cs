using ChatBotClima.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChatBotClima.Controllers
{
    public class ChatController : Controller
    {
        private readonly WeatherService _weatherService;
        private readonly NewsService _newsService;
        private readonly CityExtractionService _cityExtractionService;
        private readonly ILogger<ChatController> _logger;

        public ChatController(
            WeatherService weatherService, 
            NewsService newsService, 
            CityExtractionService cityExtractionService,
            ILogger<ChatController> logger)
        {
            _weatherService = weatherService;
            _newsService = newsService;
            _cityExtractionService = cityExtractionService;
            _logger = logger;
        }

        public IActionResult Index() => View();

        [HttpPost]
        public async Task<IActionResult> GetResponse(string userMessage)
        {
            _logger.LogInformation("Recebida mensagem do usuário: {UserMessage}", userMessage);

            string response = string.Empty;

            if (userMessage.ToLower().Contains("clima") || userMessage.ToLower().Contains("tempo"))
            {
                var cidade = _cityExtractionService.ExtractCity(userMessage);
                if (string.IsNullOrWhiteSpace(cidade))
                {
                    response = "Por favor, diga o nome de uma cidade para que eu possa consultar o clima.<br><br>Exemplo: 'Como está o clima em São Paulo?'";
                    _logger.LogWarning("Cidade não informada na mensagem.");
                }
                else
                {
                    var clima = await _weatherService.GetWeatherAsync(cidade);
                    if (clima != null)
                    {
                        response = $"O clima em {cidade} está {clima.Description} com {clima.Temperature}°C.";
                        _logger.LogInformation("Resposta do clima gerada com sucesso para: {Cidade}", cidade);
                    }
                    else
                    {
                        response = $"Não consegui obter o clima de {cidade}. Verifique se o nome está correto ou tente uma cidade próxima.";
                        _logger.LogError("Erro ao obter dados da API para a cidade: {Cidade}", cidade);
                    }
                }
            }
            else if (userMessage.ToLower().Contains("notícia") || userMessage.ToLower().Contains("notícias") || userMessage.ToLower().Contains("noticia") || userMessage.ToLower().Contains("noticias"))
            {
                var topic = _cityExtractionService.ExtractTopic(userMessage);

                var articles = await _newsService.GetTopHeadlinesAsync(topic);

                if (articles.Count == 0)
                {
                    response = $"Não consegui obter notícias sobre {topic}. Tente um tópico diferente ou tente novamente mais tarde.";
                    _logger.LogError("Erro ao obter dados da API de notícias para o tópico: {Topic}", topic);
                }
                else
                {
                    response = $"Aqui estão as principais notícias sobre '{topic}':<br><br>";
                    foreach (var article in articles)
                    {
                        response += $"• {article.Title}<br>";
                        response += $"&nbsp;&nbsp;&nbsp;&nbsp;<a href='{article.Url}' target='_blank'>Ler mais</a><br><br>";
                    }

                    _logger.LogInformation("Resposta de notícias gerada com sucesso para o tópico: {Topic}", topic);
                }
            }
            else
            {
                response = "Olá! Posso ajudar você com:<br><br>" +
                          "• <strong>Informações sobre clima:</strong> 'Como está o clima em São Paulo?'<br>" +
                          "• <strong>Notícias:</strong> 'Quero notícias sobre tecnologia' ou 'Notícias sobre política'";
                _logger.LogInformation("Mensagem fora do escopo recebida.");
            }

            return Json(new { response });
        }
    }
}
