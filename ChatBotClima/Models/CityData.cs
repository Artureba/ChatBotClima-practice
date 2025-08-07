namespace ChatBotClima.Models
{
    public class CityData
    {
        public string Name { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string FullName => $"{Name}, {State}";
    }
} 