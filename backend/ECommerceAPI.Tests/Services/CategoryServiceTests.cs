
using ECommerceAPI.Models;
using ECommerceAPI.Repositories;
using ECommerceAPI.Services;
using Moq;
using Xunit;

namespace ECommerceAPI.Tests.Services
{
    public class CategoryServiceTests
    {
        // 1. Get All Categories
        [Fact]
        public async Task GetAllCategoriesAsync_Should_Return_Categories()
        {
            var mockRepository = new Mock<ICategoryRepository>();

            var expectedCategories = new List<Category>
            {
                new Category
                {
                    CategoryId = 1,
                    CategoryName = "Electronics"
                }
            };

            mockRepository
                .Setup(repo => repo.GetAllAsync())
                .ReturnsAsync(expectedCategories);

            var service = new CategoryService(mockRepository.Object);

            var result = await service.GetAllCategoriesAsync();

            Assert.Same(expectedCategories, result);

            mockRepository.Verify(
                repo => repo.GetAllAsync(),
                Times.Once
            );
        }

        // 2. Get Category By ID
        [Fact]
        public async Task GetCategoryByIdAsync_Should_Return_Category()
        {
            var mockRepository = new Mock<ICategoryRepository>();

            var expectedCategory = new Category
            {
                CategoryId = 1,
                CategoryName = "Electronics"
            };

            mockRepository
                .Setup(repo => repo.GetByIdAsync(1))
                .ReturnsAsync(expectedCategory);

            var service = new CategoryService(mockRepository.Object);

            var result = await service.GetCategoryByIdAsync(1);

            Assert.NotNull(result);
            Assert.Equal("Electronics", result.CategoryName);

            mockRepository.Verify(
                repo => repo.GetByIdAsync(1),
                Times.Once
            );
        }

        // 3. Create Category
        [Fact]
        public async Task CreateCategoryAsync_Should_Return_Created_Category()
        {
            var mockRepository = new Mock<ICategoryRepository>();

            var category = new Category
            {
                CategoryName = "Mobiles"
            };

            mockRepository
                .Setup(repo => repo.AddAsync(category))
                .ReturnsAsync(category);

            var service = new CategoryService(mockRepository.Object);

            var result = await service.CreateCategoryAsync(category);

            Assert.Same(category, result);

            mockRepository.Verify(
                repo => repo.AddAsync(category),
                Times.Once
            );
        }

        // 4. Update Category
        [Fact]
        public async Task UpdateCategoryAsync_Should_Return_True()
        {
            var mockRepository = new Mock<ICategoryRepository>();

            var category = new Category
            {
                CategoryId = 1,
                CategoryName = "Updated Electronics"
            };

            mockRepository
                .Setup(repo => repo.UpdateAsync(category))
                .ReturnsAsync(true);

            var service = new CategoryService(mockRepository.Object);

            var result = await service.UpdateCategoryAsync(category);

            Assert.True(result);

            mockRepository.Verify(
                repo => repo.UpdateAsync(category),
                Times.Once
            );
        }

        // 5. Delete Category
        [Fact]
        public async Task DeleteCategoryAsync_Should_Return_True()
        {
            var mockRepository = new Mock<ICategoryRepository>();

            mockRepository
                .Setup(repo => repo.DeleteAsync(1))
                .ReturnsAsync(true);

            var service = new CategoryService(mockRepository.Object);

            var result = await service.DeleteCategoryAsync(1);

            Assert.True(result);

            mockRepository.Verify(
                repo => repo.DeleteAsync(1),
                Times.Once
            );
        }
    }
}
