using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;
using SRP.Application.Interfaces;
using SRP.Infrastructure.Dto;
using SRP.Infrastructure.Services;

namespace SRP.Tests.Services
{
    public class MockDiscountsServiceTests
    {
        private readonly Mock<ILogger<IDiscountServices>> _mockLogger;

        public MockDiscountsServiceTests()
        {
            _mockLogger = new Mock<ILogger<IDiscountServices>>();
        }

        private Mock<HttpMessageHandler> CreateMockHttpMessageHandler(HttpResponseMessage response)
        {
            var mockHttpMessageHandler = new Mock<HttpMessageHandler>();

            mockHttpMessageHandler
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(response);

            return mockHttpMessageHandler;
        }

        [Fact]
        public async Task GetDiscountAsync_ShouldReturnDiscount_WhenProductExists()
        {
            var mockResponse = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(
                JsonSerializer.Serialize(new[]
                {
                    new MockDiscountDto
                    {
                        ProductId = "1",
                        DiscountPercentage = 15
                    }
                }),
                Encoding.UTF8,
                "application/json"
            )
            };

            var mockHttpMessageHandler = CreateMockHttpMessageHandler(mockResponse);
            var httpClient = new HttpClient(mockHttpMessageHandler.Object)
            {
                BaseAddress = new Uri("https://mockapi.io/api/v1/")
            };

            var service = new DiscountServices(httpClient);

            var discount = await service.GetDiscountAsync(1);

            Assert.Equal(15, discount);
        }

        [Theory]
        [InlineData(HttpStatusCode.NotFound, "[]", 0, "Cuando la API devuelve 404")]
        [InlineData(HttpStatusCode.InternalServerError, "[]", 0, "Cuando la API devuelve 500")]
        [InlineData(HttpStatusCode.OK, "[]", 999, "Cuando el producto no existe")]
        public async Task GetDiscountAsync_ShouldReturnZero_WhenErrorOccurs(HttpStatusCode statusCode,string responseContent,int productId,string scenario)
        {
            // Arrange
            var mockResponse = new HttpResponseMessage
            {
                StatusCode = statusCode,
                Content = new StringContent(responseContent, Encoding.UTF8, "application/json")
            };

            var mockHttpMessageHandler = CreateMockHttpMessageHandler(mockResponse);
            var httpClient = new HttpClient(mockHttpMessageHandler.Object)
            {
                BaseAddress = new Uri("https://mockapi.io/api/v1/")
            };

            var service = new DiscountServices(httpClient);

            var discount = await service.GetDiscountAsync(productId);

            Assert.Equal(0, discount);
        }
    }
}