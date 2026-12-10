
using ECommerceAPI.Data;
using ECommerceAPI.DTOs;
using ECommerceAPI.Models;
using ECommerceAPI.Services;
using Microsoft.EntityFrameworkCore;

namespace ECommerceAPI.Tests.Services
{
    public class CartServiceTests
    {
        private AppDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        private async Task SeedData(AppDbContext context)
        {
            var category = new Category
            {
                CategoryId = 1,
                CategoryName = "Electronics"
            };

            var user = new User
            {
                UserId = 1,
                Name = "Test User",
                Email = "test@example.com",
                PasswordHash = "test-hash"
            };

            var product = new Product
            {
                ProductId = 1,
                ProductName = "Headphones",
                Price = 3500,
                CategoryId = 1,
                IsActive = true
            };

            context.Categories.Add(category);
            context.Users.Add(user);
            context.Products.Add(product);

            await context.SaveChangesAsync();
        }

        [Fact]
        public async Task GetCartAsync_Should_Return_Empty_List_When_Cart_Does_Not_Exist()
        {
            using var context = CreateContext();
            var service = new CartService(context);

            var result = await service.GetCartAsync(1);

            Assert.Empty(result);
        }

        [Fact]
        public async Task AddToCartAsync_Should_Add_New_Product()
        {
            using var context = CreateContext();
            await SeedData(context);

            var service = new CartService(context);

            await service.AddToCartAsync(1, new AddToCartDto
            {
                ProductId = 1,
                Quantity = 2
            });

            var result = await service.GetCartAsync(1);

            Assert.Single(result);
            Assert.Equal("Headphones", result[0].ProductName);
            Assert.Equal(2, result[0].Quantity);
            Assert.Equal(7000, result[0].SubTotal);
        }

        [Fact]
        public async Task AddToCartAsync_Should_Increase_Existing_Product_Quantity()
        {
            using var context = CreateContext();
            await SeedData(context);

            var service = new CartService(context);

            await service.AddToCartAsync(1, new AddToCartDto
            {
                ProductId = 1,
                Quantity = 2
            });

            await service.AddToCartAsync(1, new AddToCartDto
            {
                ProductId = 1,
                Quantity = 3
            });

            var result = await service.GetCartAsync(1);

            Assert.Single(result);
            Assert.Equal(5, result[0].Quantity);
        }

        [Fact]
        public async Task AddToCartAsync_Should_Throw_When_Product_Is_Inactive()
        {
            using var context = CreateContext();
            await SeedData(context);

            var product = await context.Products.FindAsync(1);
            product!.IsActive = false;
            await context.SaveChangesAsync();

            var service = new CartService(context);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                service.AddToCartAsync(1, new AddToCartDto
                {
                    ProductId = 1,
                    Quantity = 1
                }));
        }

        [Fact]
        public async Task AddToCartAsync_Should_Throw_When_Quantity_Exceeds_100()
        {
            using var context = CreateContext();
            await SeedData(context);

            var service = new CartService(context);

            await service.AddToCartAsync(1, new AddToCartDto
            {
                ProductId = 1,
                Quantity = 60
            });

            await Assert.ThrowsAsync<ArgumentException>(() =>
                service.AddToCartAsync(1, new AddToCartDto
                {
                    ProductId = 1,
                    Quantity = 50
                }));
        }

        [Fact]
        public async Task UpdateCartItemAsync_Should_Update_Quantity()
        {
            using var context = CreateContext();
            await SeedData(context);

            var service = new CartService(context);

            await service.AddToCartAsync(1, new AddToCartDto
            {
                ProductId = 1,
                Quantity = 2
            });

            var item = await context.CartItems.FirstAsync();

            await service.UpdateCartItemAsync(1, item.CartItemId,
                new UpdateCartItemDto { Quantity = 5 });

            var result = await service.GetCartAsync(1);

            Assert.Equal(5, result[0].Quantity);
        }

        [Fact]
        public async Task RemoveCartItemAsync_Should_Remove_Product()
        {
            using var context = CreateContext();
            await SeedData(context);

            var service = new CartService(context);

            await service.AddToCartAsync(1, new AddToCartDto
            {
                ProductId = 1,
                Quantity = 2
            });

            var item = await context.CartItems.FirstAsync();

            await service.RemoveCartItemAsync(1, item.CartItemId);

            var result = await service.GetCartAsync(1);

            Assert.Empty(result);
        }

        [Fact]
        public async Task ClearCartAsync_Should_Remove_All_Items()
        {
            using var context = CreateContext();
            await SeedData(context);

            var service = new CartService(context);

            await service.AddToCartAsync(1, new AddToCartDto
            {
                ProductId = 1,
                Quantity = 2
            });

            await service.ClearCartAsync(1);

            var result = await service.GetCartAsync(1);

            Assert.Empty(result);
        }
    }
}
