
using ECommerceAPI.Controllers;
using ECommerceAPI.Models;
using ECommerceAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace ECommerceAPI.Tests
{
    public class CategoriesControllerTests
    {
        // 1. GET All Categories
        [Fact]
        public async Task GetAll_ReturnsAllCategories()
        {
            var mockService = new Mock<ICategoryService>();

            var categories = new List<Category>
            {
                new Category
                {
                    CategoryId = 1,
                    CategoryName = "Electronics"
                },
                new Category
                {
                    CategoryId = 2,
                    CategoryName = "Mobiles"
                }
            };

            mockService
                .Setup(s => s.GetAllCategoriesAsync())
                .ReturnsAsync(categories);

            var controller = new CategoriesController(mockService.Object);

            var result = await controller.GetAll();

            var okResult = Assert.IsType<OkObjectResult>(result);

            var returnedCategories =
                Assert.IsAssignableFrom<IEnumerable<Category>>(okResult.Value);

            Assert.Equal(2, returnedCategories.Count());
        }

        // 2. GET Category By Existing ID
        [Fact]
        public async Task GetById_ExistingId_ReturnsCategory()
        {
            var mockService = new Mock<ICategoryService>();

            var category = new Category
            {
                CategoryId = 1,
                CategoryName = "Electronics"
            };

            mockService
                .Setup(s => s.GetCategoryByIdAsync(1))
                .ReturnsAsync(category);

            var controller = new CategoriesController(mockService.Object);

            var result = await controller.GetById(1);

            var okResult = Assert.IsType<OkObjectResult>(result);

            var returnedCategory =
                Assert.IsType<Category>(okResult.Value);

            Assert.Equal("Electronics", returnedCategory.CategoryName);
        }

        // 3. GET Category By Invalid ID
        [Fact]
        public async Task GetById_InvalidId_ReturnsNotFound()
        {
            var mockService = new Mock<ICategoryService>();

            mockService
                .Setup(s => s.GetCategoryByIdAsync(999))
                .ReturnsAsync((Category?)null);

            var controller = new CategoriesController(mockService.Object);

            var result = await controller.GetById(999);

            Assert.IsType<NotFoundResult>(result);
        }

        // 4. CREATE Category
        [Fact]
        public async Task Create_ValidData_ReturnsCreated()
        {
            var mockService = new Mock<ICategoryService>();

            var category = new Category
            {
                CategoryId = 1,
                CategoryName = "Electronics"
            };

            mockService
                .Setup(s => s.CreateCategoryAsync(category))
                .ReturnsAsync(category);

            var controller = new CategoriesController(mockService.Object);

            var result = await controller.Create(category);

            var createdResult =
                Assert.IsType<CreatedAtActionResult>(result);

            Assert.Equal(201, createdResult.StatusCode);
            Assert.Equal(1, category.CategoryId);
        }

        // 5. UPDATE Category
        [Fact]
        public async Task Update_ValidData_ReturnsNoContent()
        {
            var mockService = new Mock<ICategoryService>();

            var category = new Category
            {
                CategoryId = 1,
                CategoryName = "Updated Electronics"
            };

            mockService
                .Setup(s => s.UpdateCategoryAsync(category))
                .ReturnsAsync(true);

            var controller = new CategoriesController(mockService.Object);

            var result = await controller.Update(1, category);

            Assert.IsType<NoContentResult>(result);
        }

        // 6. DELETE Category
        [Fact]
        public async Task Delete_ExistingId_ReturnsNoContent()
        {
            var mockService = new Mock<ICategoryService>();

            mockService
                .Setup(s => s.DeleteCategoryAsync(1))
                .ReturnsAsync(true);

            var controller = new CategoriesController(mockService.Object);

            var result = await controller.Delete(1);

            Assert.IsType<NoContentResult>(result);
        }
    }
}
