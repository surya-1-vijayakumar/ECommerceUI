
using ECommerceAPI.Models;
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

            var expectedProducts = new List<Product>
            {
                new Product
                {
                    ProductId = 1,
                    ProductName = "Laptop",
                    Price = 45000,
                    CategoryId = 1
                }
            };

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

        [Fact]
        public async Task GetProductByIdAsync_Should_Return_Product()
        {
            // Arrange
            var mockRepository = new Mock<IProductRepository>();

            var expectedProduct = new Product
            {
                ProductId = 1,
                ProductName = "Laptop",
                Price = 45000,
                CategoryId = 1
            };

            mockRepository
                .Setup(repo => repo.GetByIdAsync(1))
                .ReturnsAsync(expectedProduct);

            var service = new ProductService(mockRepository.Object);

            // Act
            var result = await service.GetProductByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Laptop", result.ProductName);
            Assert.Equal(45000, result.Price);

            mockRepository.Verify(
                repo => repo.GetByIdAsync(1),
                Times.Once
            );
        }

        [Fact]
        public async Task CreateProductAsync_Should_Return_Created_Product()
        {
            // Arrange
            var mockRepository = new Mock<IProductRepository>();

            var product = new Product
            {
                ProductName = "Mobile",
                Price = 25000,
                CategoryId = 1
            };

            mockRepository
                .Setup(repo => repo.AddAsync(product))
                .ReturnsAsync(product);

            var service = new ProductService(mockRepository.Object);

            // Act
            var result = await service.CreateProductAsync(product);

            // Assert
            Assert.Same(product, result);

            mockRepository.Verify(
                repo => repo.AddAsync(product),
                Times.Once
            );
        }

        [Fact]
        public async Task UpdateProductAsync_Should_Return_True()
        {
            // Arrange
            var mockRepository = new Mock<IProductRepository>();

            var product = new Product
            {
                ProductId = 1,
                ProductName = "Updated Laptop",
                Price = 50000,
                CategoryId = 1
            };

            mockRepository
                .Setup(repo => repo.UpdateAsync(product))
                .ReturnsAsync(true);

            var service = new ProductService(mockRepository.Object);

            // Act
            var result = await service.UpdateProductAsync(product);

            // Assert
            Assert.True(result);

            mockRepository.Verify(
                repo => repo.UpdateAsync(product),
                Times.Once
            );
        }

        [Fact]
        public async Task DeleteProductAsync_Should_Return_True()
        {
            // Arrange
            var mockRepository = new Mock<IProductRepository>();

            mockRepository
                .Setup(repo => repo.DeleteAsync(1))
                .ReturnsAsync(true);

            var service = new ProductService(mockRepository.Object);

            // Act
            var result = await service.DeleteProductAsync(1);

            // Assert
            Assert.True(result);

            mockRepository.Verify(
                repo => repo.DeleteAsync(1),
                Times.Once
            );
        }
    }
}
