
using ECommerceAPI.Controllers;
using ECommerceAPI.Data;
using ECommerceAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAPI.Tests
{
    public class ProductsControllerTests
    {
        [Fact]
        public async Task GetProducts_ReturnsAllProducts()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new AppDbContext(options);

            context.Products.AddRange(
                new Product
                {
                    ProductId = 1,
                    ProductName = "Laptop",
                    Price = 55000,
                    CategoryId = 1
                },
                new Product
                {
                    ProductId = 2,
                    ProductName = "Mobile",
                    Price = 25000,
                    CategoryId = 1
                }
            );

            await context.SaveChangesAsync();

            var controller = new ProductsController(context);

            // Act
            var result = await controller.GetProducts();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            var products = Assert.IsAssignableFrom<IEnumerable<Product>>(
                okResult.Value
            );

            Assert.Equal(2, products.Count());
        }

        [Fact]
        public async Task GetProductById_ExistingId_ReturnsProduct()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new AppDbContext(options);

            var product = new Product
            {
                ProductId = 1,
                ProductName = "Laptop",
                Price = 55000,
                CategoryId = 1
            };

            context.Products.Add(product);
            await context.SaveChangesAsync();

            var controller = new ProductsController(context);

            // Act
            var result = await controller.GetProductById(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            var returnedProduct = Assert.IsType<Product>(okResult.Value);

            Assert.Equal(1, returnedProduct.ProductId);
            Assert.Equal("Laptop", returnedProduct.ProductName);
        }

        [Fact]
        public async Task GetProductById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new AppDbContext(options);

            var controller = new ProductsController(context);

            // Act
            var result = await controller.GetProductById(999);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);

            Assert.Equal("Product not found", notFoundResult.Value);
        }

        [Fact]
        public async Task CreateProduct_ValidData_ReturnsCreated()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new AppDbContext(options);
            context.Categories.Add(new Category
            {
                CategoryId = 1,
                CategoryName = "Electronics"
            });
            await context.SaveChangesAsync();

            var controller = new ProductsController(context);

            var dto = new ECommerceAPI.DTOs.ProductCreateDto
            {
                ProductName = "Laptop",
                Description = "Dell Laptop",
                Price = 55000,
                CategoryId = 1
            };

            var result = await controller.CreateProduct(dto);

            var created = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(201, created.StatusCode);
            Assert.Single(context.Products);
        }
        [Fact]
        public async Task UpdateProduct_ValidData_ReturnsNoContent()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new AppDbContext(options);

            context.Products.Add(new Product
            {
                ProductId = 1,
                ProductName = "Laptop",
                Description = "Dell",
                Price = 55000,
                CategoryId = 1
            });

            await context.SaveChangesAsync();

            var controller = new ProductsController(context);

            var dto = new ECommerceAPI.DTOs.ProductUpdateDto
            {
                ProductName = "Updated Laptop",
                Description = "Dell Updated",
                Price = 60000,
                CategoryId = 1
            };

            var result = await controller.UpdateProduct(1, dto);

            Assert.IsType<NoContentResult>(result);

            var updated = await context.Products.FindAsync(1);
            Assert.Equal("Updated Laptop", updated!.ProductName);
        }
        [Fact]
        public async Task DeleteProduct_ExistingId_ReturnsNoContent()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new AppDbContext(options);

            context.Products.Add(new Product
            {
                ProductId = 1,
                ProductName = "Laptop",
                Description = "Dell",
                Price = 55000,
                CategoryId = 1
            });

            await context.SaveChangesAsync();

            var controller = new ProductsController(context);

            var result = await controller.DeleteProduct(1);

            Assert.IsType<NoContentResult>(result);
            Assert.Empty(context.Products);
        }
    }


}
