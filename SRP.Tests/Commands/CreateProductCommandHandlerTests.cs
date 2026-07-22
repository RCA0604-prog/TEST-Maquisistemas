using Moq;
using SRP.Application.Commands.CreateProduct;
using SRP.Application.Interfaces;
using SRP.Domain.Entities;
using SRP.Domain.Enums;
using SRP.Tests.Helpers;

namespace SRP.Tests.Commands
{
    public class CreateProductCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldCreateProduct_WhenCommandIsValid()
        {
            var mockRepository = new Mock<IProductRepository>();

            Product? product = null;

            mockRepository.Setup(r => r.AddAsync(It.IsAny<Product>()))
                .Callback<Product>(pd => product = pd)
                .Returns(Task.CompletedTask);

            var handler = new CreateProductHandler(mockRepository.Object);
            var command = TestDataFactory.ValidCreateProductCommand();

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(command.Name, result.Data.ProductName);
            Assert.Equal(Enum.GetName(typeof(StatusProduct), StatusProduct.Active), result.Data.StatusName);

            mockRepository.Verify(x => x.AddAsync(It.IsAny<Product>()), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldReturnError_WhenNameIsEmpty()
        {
            var mockRepository = new Mock<IProductRepository>();
            var handler = new CreateProductHandler(mockRepository.Object);
            var command = TestDataFactory.InvalidCreateProductCommandByName();
            await Assert.ThrowsAsync<ArgumentException>(() => handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ShouldReturnError_WhenPriceIsZeroOrNegative()
        {
            var mockRepository = new Mock<IProductRepository>();
            var handler = new CreateProductHandler(mockRepository.Object);
            var command = TestDataFactory.InvalidCreateProductCommandByPrice();
            await Assert.ThrowsAsync<ArgumentException>(() => handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ShouldReturnError_WhenStockIsZeroOrNegative()
        {
            var mockRepository = new Mock<IProductRepository>();
            var handler = new CreateProductHandler(mockRepository.Object);
            var command = TestDataFactory.InvalidCreateProductCommandByStock();
            await Assert.ThrowsAsync<ArgumentException>(() => handler.Handle(command, CancellationToken.None));
        }

    }
}
