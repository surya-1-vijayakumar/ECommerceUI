
using ECommerceAPI.Repositories;
using ECommerceAPI.Services;
using Moq;
using Xunit;

namespace ECommerceAPI.Tests.Services
{
    public class ProductServiceTests
    {
        [Fact]
        public async Task GetAllProductsAsync_Should_Return_Products()
        {
            // Arrange
            var mockRepository = new Mock<IProductRepository>();

            var expectedProducts = new List<ECommerceAPI.Models.Product>();

            mockRepository
                .Setup(repo => repo.GetAllAsync())
                .ReturnsAsync(expectedProducts);

            var service = new ProductService(mockRepository.Object);

            // Act
            var result = await service.GetAllProductsAsync();

            // Assert
            Assert.Same(expectedProducts, result);

            mockRepository.Verify(
                repo => repo.GetAllAsync(),
                Times.Once
            );
        }
    }
}
