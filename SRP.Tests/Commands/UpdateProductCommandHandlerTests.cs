using System.Net;
using Moq;
using SRP.Application.Commands.UpdateProduct;
using SRP.Application.Interfaces;
using SRP.Domain.Entities;
using SRP.Domain.Enums;
using SRP.Tests.Helpers;

namespace SRP.Tests.Commands
{
    public class UpdateProductCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldUpdateProduct_WhenCommandIsValid()
        {
            var mockRepository = new Mock<IProductRepository>();
            var productToWork = TestDataFactory.CreateProductToWork(1, "Producto Original", "prueba", (int)StatusProduct.Active, 50, 85.50m);

            Product? updatedProduct = null;

            mockRepository.Setup(r => r.GetByIdAsync(It.IsAny<int>()))
                .ReturnsAsync(productToWork);

            mockRepository.Setup(r => r.UpdateAsync(It.IsAny<Product>()))
                .Callback<Product>(pd => updatedProduct = pd)
                .Returns(Task.CompletedTask);

            var handler = new UpdateProductHandler(mockRepository.Object);
            var command = TestDataFactory.ValidUpdateProductCommand();

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(command.ProductId, result.Data.ProductId);
            Assert.Equal(command.Name, result.Data.ProductName);

            Assert.NotNull(updatedProduct);
            Assert.Equal(command.ProductId, updatedProduct.ProductId);
            Assert.Equal(command.Name, updatedProduct.Name);
            Assert.Equal(command.Status, updatedProduct.StatusCode);
            Assert.Equal(command.Stock, updatedProduct.Stock);
            Assert.Equal(command.Price, updatedProduct.Price);

            mockRepository.Verify(x => x.GetByIdAsync(command.ProductId), Times.Once);
            mockRepository.Verify(x => x.UpdateAsync(It.IsAny<Product>()), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldReturnErrorInUpdate_WhenProductNotFound()
        {
            var mockRepository = new Mock<IProductRepository>();

            mockRepository.Setup(r => r.GetByIdAsync(It.IsAny<int>()))
                .ReturnsAsync((Product?)null);

            var handler = new UpdateProductHandler(mockRepository.Object);
            var command = TestDataFactory.InvalidUpdateProductCommandById();

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.NotNull(result);
            Assert.False(result.Success);
            Assert.Equal((int)HttpStatusCode.NotFound, result.StatusCode);
            Assert.Null(result.Data);

            mockRepository.Verify(x => x.UpdateAsync(It.IsAny<Product>()), Times.Never);
        }

        [Fact]
        public async Task Handle_ShouldReturnErrorInUpdate_WhenNameIsEmpty()
        {
            var mockRepository = new Mock<IProductRepository>();

            var existingProduct = TestDataFactory.CreateProductToWork(1, "Producto Original", "prueba", (int)StatusProduct.Active, 50, 85.50m);

            mockRepository.Setup(r => r.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(existingProduct);

            var handler = new UpdateProductHandler(mockRepository.Object);
            var command = TestDataFactory.InvalidUpdateProductCommandByName();

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.NotNull(result);
            Assert.False(result.Success);
            Assert.Equal((int)HttpStatusCode.BadRequest, result.StatusCode);
            Assert.Null(result.Data);

            mockRepository.Verify(x => x.UpdateAsync(It.IsAny<Product>()), Times.Never);
        }

        [Fact]
        public async Task Handle_ShouldReturnErrorInUpdate_WhenPriceIsCeroOrNegative()
        {
            var mockRepository = new Mock<IProductRepository>();

            var existingProduct = TestDataFactory.CreateProductToWork(1, "Producto Original", "prueba", (int)StatusProduct.Active, 50, 85.50m);

            mockRepository.Setup(r => r.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(existingProduct);

            var handler = new UpdateProductHandler(mockRepository.Object);
            var command = TestDataFactory.InvalidUpdateProductCommandByPrice();

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.NotNull(result);
            Assert.False(result.Success);
            Assert.Equal((int)HttpStatusCode.BadRequest, result.StatusCode);
            Assert.Null(result.Data);

            mockRepository.Verify(x => x.UpdateAsync(It.IsAny<Product>()), Times.Never);
        }

        [Fact]
        public async Task Handle_ShouldReturnErrorInUpdate_WhenStockIsCeroOrNegative()
        {
            var mockRepository = new Mock<IProductRepository>();

            var existingProduct = TestDataFactory.CreateProductToWork(1, "Producto Original", "prueba", (int)StatusProduct.Active, 50, 85.50m);

            mockRepository.Setup(r => r.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(existingProduct);

            var handler = new UpdateProductHandler(mockRepository.Object);
            var command = TestDataFactory.InvalidUpdateProductCommandByStock();

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.NotNull(result);
            Assert.False(result.Success);
            Assert.Equal((int)HttpStatusCode.BadRequest, result.StatusCode);
            Assert.Null(result.Data);

            mockRepository.Verify(x => x.UpdateAsync(It.IsAny<Product>()), Times.Never);
        }
    }
}