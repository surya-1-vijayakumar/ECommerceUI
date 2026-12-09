
using ECommerceAPI.Controllers;
using ECommerceAPI.Data;
using ECommerceAPI.Models;
using ECommerceAPI.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ECommerceAPI.Tests
{
    public class ProductsControllerTests
    {
        // 1. GET All Products
        [Fact]
        public async Task GetProducts_ReturnsAllProducts()
        {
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

            var result = await controller.GetProducts();

            var okResult = Assert.IsType<OkObjectResult>(result);

            var products = Assert.IsAssignableFrom<IEnumerable<Product>>(
                okResult.Value
            );

            Assert.Equal(2, products.Count());
        }

        // 2. GET Product By Existing ID
        [Fact]
        public async Task GetProductById_ExistingId_ReturnsProduct()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new AppDbContext(options);

            context.Products.Add(new Product
            {
                ProductId = 1,
                ProductName = "Laptop",
                Price = 55000,
                CategoryId = 1
            });

            await context.SaveChangesAsync();

            var controller = new ProductsController(context);

            var result = await controller.GetProductById(1);

            var okResult = Assert.IsType<OkObjectResult>(result);

            var returnedProduct = Assert.IsType<Product>(okResult.Value);

            Assert.Equal(1, returnedProduct.ProductId);
            Assert.Equal("Laptop", returnedProduct.ProductName);
        }

        // 3. GET Product By Invalid ID
        [Fact]
        public async Task GetProductById_InvalidId_ReturnsNotFound()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new AppDbContext(options);

            var controller = new ProductsController(context);

            var result = await controller.GetProductById(999);

            var notFoundResult =
                Assert.IsType<NotFoundObjectResult>(result);

            Assert.Equal("Product not found", notFoundResult.Value);
        }

        // 4. CREATE Product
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

            var dto = new ProductCreateDto
            {
                ProductName = "Laptop",
                Description = "Dell Laptop",
                Price = 55000,
                CategoryId = 1,
                IsActive = true
            };

            var result = await controller.CreateProduct(dto);

            var created = Assert.IsType<CreatedAtActionResult>(result);

            Assert.Equal(201, created.StatusCode);
            Assert.Single(context.Products);
        }

        // 5. UPDATE Product
        [Fact]
        public async Task UpdateProduct_ValidData_ReturnsOk()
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

            var dto = new ProductUpdateDto
            {
                ProductName = "Updated Laptop",
                Description = "Dell Updated",
                Price = 60000,
                CategoryId = 1,
                IsActive = true
            };

            var result = await controller.UpdateProduct(1, dto);

            var okResult = Assert.IsType<OkObjectResult>(result);

            var returnedProduct = Assert.IsType<Product>(okResult.Value);

            Assert.Equal("Updated Laptop", returnedProduct.ProductName);

            var updated = await context.Products.FindAsync(1);

            Assert.Equal("Updated Laptop", updated!.ProductName);
            Assert.Equal(60000, updated.Price);
        }

        // 6. DELETE Product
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
