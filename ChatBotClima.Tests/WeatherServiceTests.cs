using ChatBotClima.Services;
using Microsoft.Extensions.Configuration;
using Moq;
using System.Net;

namespace ChatBotClima.Tests
{
    public class WeatherServiceTests
    {
        [Fact]
        public async Task GetWeatherAsync_ReturnsWeatherInfo_WhenApiResponseIsValid()
        {
            // Arrange
            var city = "Belo Horizonte";
            var apiKey = "test-api-key";
            var responseContent = """
            {
                "main": { "temp": 25 },
                "weather": [{ "description": "ensolarado" }]
            }
            """;

            var configMock = new Mock<IConfiguration>();
            configMock.Setup(c => c["OpenWeatherMap:ApiKey"]).Returns(apiKey);

            var httpMessageHandler = new Mock<HttpMessageHandler>();
            httpMessageHandler
                .Setup(x => x.Send(It.IsAny<HttpRequestMessage>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(responseContent),
                });

            var httpClient = new HttpClient(httpMessageHandler.Object);
            var service = new WeatherService(httpClient, configMock.Object);

            // Act
            var result = await service.GetWeatherAsync(city);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(25, result.Temperature);
            Assert.Equal("ensolarado", result.Description);
        }

        [Fact]
        public async Task GetWeatherAsync_ReturnsNull_WhenApiResponseIsInvalid()
        {
            var city = "CidadeInvalida";
            var configMock = new Mock<IConfiguration>();
            configMock.Setup(c => c["OpenWeatherMap:ApiKey"]).Returns("chave-fake");

            var httpMessageHandler = new Mock<HttpMessageHandler>();
            httpMessageHandler
                .Setup(x => x.Send(It.IsAny<HttpRequestMessage>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.NotFound
                });

            var httpClient = new HttpClient(httpMessageHandler.Object);
            var service = new WeatherService(httpClient, configMock.Object);

            var result = await service.GetWeatherAsync(city);

            Assert.Null(result);
        }
    }

    public static class HttpMessageHandlerExtensions
    {
        public static Task<HttpResponseMessage> Send(this HttpMessageHandler handler, HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
        }
    }
}
