using ChatBotClima.Models;
using System.Text.RegularExpressions;

namespace ChatBotClima.Services
{
    public class CityExtractionService
    {
        private readonly Dictionary<string, List<string>> _citiesByState;
        private readonly List<string> _commonTopics;

        public CityExtractionService()
        {
            _citiesByState = InitializeCities();
            _commonTopics = InitializeTopics();
        }

        public string ExtractCity(string message)
        {
            var words = message.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            
            // Remove palavras comuns que não são cidades e limpa pontuação
            var filteredWords = words.Where(w => !IsCommonWord(w))
                                   .Select(w => CleanWord(w))
                                   .Where(w => !string.IsNullOrWhiteSpace(w))
                                   .ToList();
            
            if (filteredWords.Count == 0) return string.Empty;

            // Tenta encontrar cidades de 1 palavra
            foreach (var word in filteredWords)
            {
                if (IsValidCity(word)) return word;
            }

            // Tenta encontrar cidades de 2 palavras
            for (int i = 0; i < filteredWords.Count - 1; i++)
            {
                var twoWordCity = $"{filteredWords[i]} {filteredWords[i + 1]}";
                if (IsValidCity(twoWordCity)) return twoWordCity;
            }

            // Tenta encontrar cidades de 3 palavras
            for (int i = 0; i < filteredWords.Count - 2; i++)
            {
                var threeWordCity = $"{filteredWords[i]} {filteredWords[i + 1]} {filteredWords[i + 2]}";
                if (IsValidCity(threeWordCity)) return threeWordCity;
            }

            // Se não encontrou, retorna a última palavra (comportamento original)
            return words.LastOrDefault() ?? string.Empty;
        }

        public string ExtractTopic(string message)
        {
            var words = message.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            
            // Remove palavras comuns que não são tópicos e limpa pontuação
            var filteredWords = words.Where(w => !IsCommonWord(w) && !IsWeatherRelated(w))
                                   .Select(w => CleanWord(w))
                                   .Where(w => !string.IsNullOrWhiteSpace(w))
                                   .ToList();
            
            if (filteredWords.Count == 0) return "Brasil"; // Tópico padrão

            // Tenta encontrar tópicos de 1 palavra
            foreach (var word in filteredWords)
            {
                if (IsValidTopic(word)) return word;
            }

            // Tenta encontrar tópicos de 2 palavras
            for (int i = 0; i < filteredWords.Count - 1; i++)
            {
                var twoWordTopic = $"{filteredWords[i]} {filteredWords[i + 1]}";
                if (IsValidTopic(twoWordTopic)) return twoWordTopic;
            }

            // Se não encontrou, retorna a primeira palavra relevante
            return filteredWords.FirstOrDefault() ?? "Brasil";
        }

        private string CleanWord(string word)
        {
            // Remove pontuação e caracteres especiais, mantendo acentos
            return Regex.Replace(word, @"[^\w\sàáâãäåæçèéêëìíîïðñòóôõöøùúûüýþÿÀÁÂÃÄÅÆÇÈÉÊËÌÍÎÏÐÑÒÓÔÕÖØÙÚÛÜÝÞß]", "");
        }

        private bool IsCommonWord(string word)
        {
            var commonWords = new[] { "o", "a", "os", "as", "um", "uma", "e", "ou", "de", "da", "do", "das", "dos", "em", "no", "na", "nos", "nas", "com", "sem", "por", "para", "clima", "tempo", "notícia", "notícias", "noticia", "noticias", "quero", "saber", "sobre", "qual", "como", "está", "estao", "está", "estão" };
            return commonWords.Contains(word.ToLower());
        }

        private bool IsWeatherRelated(string word)
        {
            var weatherWords = new[] { "clima", "tempo", "temperatura", "chuva", "sol", "nublado", "ensolarado", "frio", "quente" };
            return weatherWords.Contains(word.ToLower());
        }

        private bool IsValidCity(string cityName)
        {
            return _citiesByState.Values.Any(cities => 
                cities.Any(city => city.Equals(cityName, StringComparison.OrdinalIgnoreCase)));
        }

        private bool IsValidTopic(string topic)
        {
            return _commonTopics.Any(t => t.Equals(topic, StringComparison.OrdinalIgnoreCase)) ||
                   topic.Length > 2; // Tópicos válidos geralmente têm mais de 2 caracteres
        }

        private Dictionary<string, List<string>> InitializeCities()
        {
            return new Dictionary<string, List<string>>
            {
                ["SP"] = new List<string> { "São Paulo", "Campinas", "Santos", "Guarulhos", "São Bernardo do Campo", "Santo André", "Osasco", "Ribeirão Preto", "Sorocaba", "Mauá" },
                ["RJ"] = new List<string> { "Rio de Janeiro", "Niterói", "Petrópolis", "Nova Iguaçu", "São Gonçalo", "Duque de Caxias", "Belford Roxo", "Campos dos Goytacazes", "Volta Redonda", "Macaé" },
                ["MG"] = new List<string> { "Belo Horizonte", "Uberlândia", "Contagem", "Juiz de Fora", "Betim", "Montes Claros", "Ribeirão das Neves", "Uberaba", "Governador Valadares", "Ipatinga" },
                ["RS"] = new List<string> { "Porto Alegre", "Caxias do Sul", "Pelotas", "Canoas", "Santa Maria", "Gravataí", "Viamão", "Novo Hamburgo", "São Leopoldo", "Alvorada" },
                ["PR"] = new List<string> { "Curitiba", "Londrina", "Maringá", "Ponta Grossa", "Cascavel", "São José dos Pinhais", "Foz do Iguaçu", "Colombo", "Guarapuava", "Paranaguá" },
                ["SC"] = new List<string> { "Florianópolis", "Joinville", "Blumenau", "Criciúma", "São José", "Lages", "Itajaí", "Chapecó", "Palhoça", "Tubarão" },
                ["BA"] = new List<string> { "Salvador", "Feira de Santana", "Vitória da Conquista", "Camaçari", "Itabuna", "Juazeiro", "Lauro de Freitas", "Ilhéus", "Jequié", "Barreiras" },
                ["CE"] = new List<string> { "Fortaleza", "Caucaia", "Juazeiro do Norte", "Maracanaú", "Sobral", "Crato", "Itapipoca", "Maranguape", "Iguatu", "Quixadá" },
                ["PE"] = new List<string> { "Recife", "Jaboatão dos Guararapes", "Olinda", "Caruaru", "Petrolina", "Paulista", "Cabo de Santo Agostinho", "Camaragibe", "Garanhuns", "Vitória de Santo Antão" },
                ["GO"] = new List<string> { "Goiânia", "Aparecida de Goiânia", "Anápolis", "Rio Verde", "Luziânia", "Águas Lindas de Goiás", "Valparaíso de Goiás", "Trindade", "Formosa", "Novo Gama" }
            };
        }

        private List<string> InitializeTopics()
        {
            return new List<string>
            {
                "política", "economia", "tecnologia", "esporte", "saúde", "educação", "cultura", "entretenimento",
                "meio ambiente", "ciência", "internacional", "nacional", "local", "Brasil", "política brasileira",
                "economia brasileira", "tecnologia brasileira", "esporte brasileiro", "saúde pública", "educação pública"
            };
        }
    }
} 