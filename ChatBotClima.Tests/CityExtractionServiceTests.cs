using ChatBotClima.Services;
using Xunit;

namespace ChatBotClima.Tests
{
    public class CityExtractionServiceTests
    {
        private readonly CityExtractionService _service;

        public CityExtractionServiceTests()
        {
            _service = new CityExtractionService();
        }

        [Theory]
        [InlineData("Como está o clima em São Paulo?", "São Paulo")]
        [InlineData("Quero saber o tempo em Belo Horizonte", "Belo Horizonte")]
        [InlineData("Clima em Rio de Janeiro", "Rio de Janeiro")]
        [InlineData("Tempo em Curitiba hoje", "Curitiba")]
        [InlineData("Como está o clima em Fortaleza?", "Fortaleza")]
        [InlineData("Quero notícias sobre tecnologia", "tecnologia")]
        [InlineData("Notícias sobre política brasileira", "política brasileira")]
        [InlineData("Me fale sobre economia", "economia")]
        public void ExtractCity_ShouldExtractCorrectCity(string message, string expectedCity)
        {
            // Act
            var result = _service.ExtractCity(message);

            // Assert
            Assert.Equal(expectedCity, result);
        }

        [Theory]
        [InlineData("Quero notícias sobre tecnologia", "tecnologia")]
        [InlineData("Notícias sobre política brasileira", "política brasileira")]
        [InlineData("Me fale sobre economia", "economia")]
        [InlineData("Notícias sobre esporte", "esporte")]
        [InlineData("Quero saber sobre saúde pública", "saúde pública")]
        public void ExtractTopic_ShouldExtractCorrectTopic(string message, string expectedTopic)
        {
            // Act
            var result = _service.ExtractTopic(message);

            // Assert
            Assert.Equal(expectedTopic, result);
        }

        [Theory]
        [InlineData("Como está o clima?", "")]
        [InlineData("Quero notícias", "Brasil")]
        [InlineData("Olá", "Brasil")]
        public void Extract_ShouldHandleEmptyCases(string message, string expected)
        {
            // Act
            var cityResult = _service.ExtractCity(message);
            var topicResult = _service.ExtractTopic(message);

            // Assert
            if (message.Contains("clima") || message.Contains("tempo"))
            {
                Assert.Equal(expected, cityResult);
            }
            else
            {
                Assert.Equal(expected, topicResult);
            }
        }

        [Fact]
        public void ExtractCity_ShouldHandleCitiesWithAccents()
        {
            // Arrange
            var message = "Clima em São Paulo";

            // Act
            var result = _service.ExtractCity(message);

            // Assert
            Assert.Equal("São Paulo", result);
        }

        [Fact]
        public void ExtractTopic_ShouldHandleTopicsWithAccents()
        {
            // Arrange
            var message = "Notícias sobre educação";

            // Act
            var result = _service.ExtractTopic(message);

            // Assert
            Assert.Equal("educação", result);
        }

        [Theory]
        [InlineData("Como está o clima em São Paulo?", "São Paulo")]
        [InlineData("Clima em Curitiba!", "Curitiba")]
        [InlineData("Tempo em Fortaleza.", "Fortaleza")]
        [InlineData("Como está o clima em Rio de Janeiro?", "Rio de Janeiro")]
        [InlineData("Quero notícias sobre tecnologia!", "tecnologia")]
        [InlineData("Notícias sobre política?", "política")]
        public void Extract_ShouldHandlePunctuation(string message, string expected)
        {
            // Act
            var cityResult = _service.ExtractCity(message);
            var topicResult = _service.ExtractTopic(message);

            // Assert
            if (message.Contains("clima") || message.Contains("tempo"))
            {
                Assert.Equal(expected, cityResult);
            }
            else
            {
                Assert.Equal(expected, topicResult);
            }
        }
    }
} 