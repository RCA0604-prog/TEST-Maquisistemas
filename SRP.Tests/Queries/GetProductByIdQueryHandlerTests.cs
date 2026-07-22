using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using Microsoft.Extensions.Caching.Memory;
using Moq;
using SRP.Application.Commands.UpdateProduct;
using SRP.Application.Interfaces;
using SRP.Application.Queries;
using SRP.Domain.Entities;
using SRP.Domain.Enums;
using SRP.Tests.Helpers;

namespace SRP.Tests.Queries
{
    public class GetProductByIdQueryHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldReturnProduct_WhenExists()
        {
            var mockRepository = new Mock<IProductRepository>();
            var mockDiscountServices = new Mock<IDiscountServices>();
            var mockCache = new Mock<IMemoryCache>();

            var existingProduct = TestDataFactory.CreateProductToWork(1, "Prueba", "prueba", (int)StatusProduct.Active, 50, 1850.50m);

            mockRepository.Setup(r => r.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(existingProduct);

            var statuses = new Dictionary<int, string> { { 0, "Active" }, { 1, "Inactive" } };

            object cachedStatuses = statuses;
            mockCache.Setup(mc => mc.TryGetValue("ProductStatuses", out cachedStatuses)).Returns(true);

            mockDiscountServices.Setup(ds => ds.GetDiscountAsync(It.IsAny<int>())).ReturnsAsync(10);

            var handler = new GetProductByIdQueryHandler(mockRepository.Object, mockDiscountServices.Object, mockCache.Object);
            var query = new GetProductByIdQuery { ProductId = 1 };

            var result = await handler.Handle(query, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(existingProduct.ProductId, result.Data.ProductId);
            Assert.Equal(existingProduct.Name, result.Data.Name);
            Assert.Equal(existingProduct.Stock, result.Data.Stock);
            Assert.Equal(existingProduct.Price, result.Data.Price);
            Assert.Equal(existingProduct.Description, result.Data.Description);

            mockRepository.Verify(x => x.GetByIdAsync(query.ProductId), Times.Once);
            mockCache.Verify(x => x.TryGetValue("ProductStatuses", out cachedStatuses), Times.Once);
            mockDiscountServices.Verify(x => x.GetDiscountAsync(It.IsAny<int>()), Times.Once);
        }


        [Fact]
        public async Task Handle_ShouldReturnError_WhenNotFound()
        {
            var mockRepository = new Mock<IProductRepository>();
            var mockDiscountServices = new Mock<IDiscountServices>();
            var mockCache = new Mock<IMemoryCache>();

            mockRepository.Setup(r => r.GetByIdAsync(It.IsAny<int>()))
                .ReturnsAsync((Product?)null);

            var handler = new GetProductByIdQueryHandler(mockRepository.Object,mockDiscountServices.Object,mockCache.Object);
            var query = new GetProductByIdQuery { ProductId = 999 };

            var result = await handler.Handle(query, CancellationToken.None);

            Assert.NotNull(result);
            Assert.False(result.Success);
            Assert.Equal((int)HttpStatusCode.NotFound, result.StatusCode);
            Assert.Null(result.Data);

            mockCache.Verify(x => x.TryGetValue(It.IsAny<object>(), out It.Ref<object>.IsAny), Times.Never);
            mockDiscountServices.Verify(x => x.GetDiscountAsync(It.IsAny<int>()), Times.Never);
        }

    }
}