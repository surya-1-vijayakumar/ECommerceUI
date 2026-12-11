
using ECommerceAPI.Data;
using ECommerceAPI.DTOs;
using ECommerceAPI.Models;
using ECommerceAPI.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ECommerceAPI.Tests.Services
{
    public class OrderServiceTests
    {
        private sealed class TestDatabase : IAsyncDisposable
        {
            public SqliteConnection Connection { get; }
            public AppDbContext Context { get; }

            public TestDatabase()
            {
                Connection = new SqliteConnection("Data Source=:memory:");
                Connection.Open();

                var options = new DbContextOptionsBuilder<AppDbContext>()
                    .UseSqlite(Connection)
                    .Options;

                Context = new AppDbContext(options);
            }

            public async Task InitializeAsync()
            {
                await Context.Database.EnsureCreatedAsync();
            }

            public async ValueTask DisposeAsync()
            {
                await Context.DisposeAsync();
                await Connection.DisposeAsync();
            }
        }

        private async Task<TestDatabase> CreateDatabaseAsync()
        {
            var database = new TestDatabase();
            await database.InitializeAsync();
            await SeedBaseDataAsync(database.Context);
            return database;
        }

        private async Task SeedBaseDataAsync(AppDbContext context)
        {
            context.Categories.Add(new Category
            {
                CategoryId = 1,
                CategoryName = "Electronics"
            });

            context.Users.Add(new User
            {
                UserId = 1,
                Name = "Test User",
                Email = "test@example.com",
                PasswordHash = "test-hash"
            });

            context.Users.Add(new User
            {
                UserId = 2,
                Name = "Another User",
                Email = "another@example.com",
                PasswordHash = "test-hash"
            });

            context.Products.Add(new Product
            {
                ProductId = 1,
                ProductName = "Headphones",
                Description = "Test product",
                Price = 3500,
                CategoryId = 1,
                IsActive = true,
                StockQuantity = 10
            });

            await context.SaveChangesAsync();
        }

        private async Task SeedCartAsync(
            AppDbContext context,
            int quantity = 2)
        {
            context.Carts.Add(new Cart
            {
                UserId = 1,
                CartItems = new List<CartItem>
                {
                    new CartItem
                    {
                        ProductId = 1,
                        Quantity = quantity
                    }
                }
            });

            await context.SaveChangesAsync();
        }

        private async Task<int> SeedOrderAsync(
            AppDbContext context,
            int userId = 1,
            string status = "Pending",
            int quantity = 2)
        {
            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                TotalAmount = 3500m * quantity,
                Status = status,
                ShippingAddress = "Test Address",
                OrderItems = new List<OrderItem>
                {
                    new OrderItem
                    {
                        ProductId = 1,
                        ProductName = "Headphones",
                        UnitPrice = 3500,
                        Quantity = quantity,
                        SubTotal = 3500m * quantity
                    }
                }
            };

            context.Orders.Add(order);
            await context.SaveChangesAsync();

            return order.OrderId;
        }

        [Fact]
        public async Task CheckoutAsync_Should_Create_Order_And_Calculate_Total()
        {
            await using var database = await CreateDatabaseAsync();
            var context = database.Context;

            await SeedCartAsync(context);

            var service = new OrderService(context);

            var result = await service.CheckoutAsync(1,
                new CreateOrderDto
                {
                    ShippingAddress = "Madurai, Tamil Nadu"
                });

            Assert.Equal(7000m, result.TotalAmount);
            Assert.Equal("Pending", result.Status);
            Assert.Single(result.OrderItems);
            Assert.Equal(2, result.OrderItems[0].Quantity);
            Assert.Equal(3500m, result.OrderItems[0].UnitPrice);

            var product = await context.Products
                .AsNoTracking()
                .FirstAsync(p => p.ProductId == 1);

            Assert.Equal(8, product.StockQuantity);
            Assert.Empty(await context.CartItems.ToListAsync());
        }

        [Fact]
        public async Task CheckoutAsync_Should_Throw_When_Cart_Is_Empty()
        {
            await using var database = await CreateDatabaseAsync();

            var service = new OrderService(database.Context);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.CheckoutAsync(1,
                    new CreateOrderDto
                    {
                        ShippingAddress = "Madurai"
                    }));
        }

        [Fact]
        public async Task CheckoutAsync_Should_Throw_When_Quantity_Is_Invalid()
        {
            await using var database = await CreateDatabaseAsync();
            var context = database.Context;

            await SeedCartAsync(context, 0);

            var service = new OrderService(context);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.CheckoutAsync(1,
                    new CreateOrderDto
                    {
                        ShippingAddress = "Madurai"
                    }));
        }

        [Fact]
        public async Task CheckoutAsync_Should_Throw_When_Stock_Is_Insufficient()
        {
            await using var database = await CreateDatabaseAsync();
            var context = database.Context;

            await SeedCartAsync(context, 20);

            var service = new OrderService(context);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.CheckoutAsync(1,
                    new CreateOrderDto
                    {
                        ShippingAddress = "Madurai"
                    }));

            var product = await context.Products
                .AsNoTracking()
                .FirstAsync(p => p.ProductId == 1);

            Assert.Equal(10, product.StockQuantity);
            Assert.Empty(await context.Orders.ToListAsync());
        }

        [Fact]
        public async Task CheckoutAsync_Should_Rollback_Stock_When_Later_Item_Fails()
        {
            await using var database = await CreateDatabaseAsync();
            var context = database.Context;

            context.Products.Add(new Product
            {
                ProductId = 2,
                ProductName = "Keyboard",
                Description = "Test keyboard",
                Price = 1000,
                CategoryId = 1,
                IsActive = true,
                StockQuantity = 1
            });

            await context.SaveChangesAsync();

            context.Carts.Add(new Cart
            {
                UserId = 1,
                CartItems = new List<CartItem>
                {
                    new CartItem
                    {
                        ProductId = 1,
                        Quantity = 2
                    },
                    new CartItem
                    {
                        ProductId = 2,
                        Quantity = 5
                    }
                }
            });

            await context.SaveChangesAsync();

            var service = new OrderService(context);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.CheckoutAsync(1,
                    new CreateOrderDto
                    {
                        ShippingAddress = "Madurai"
                    }));

            var firstProduct = await context.Products
                .AsNoTracking()
                .FirstAsync(p => p.ProductId == 1);

            var secondProduct = await context.Products
                .AsNoTracking()
                .FirstAsync(p => p.ProductId == 2);

            Assert.Equal(10, firstProduct.StockQuantity);
            Assert.Equal(1, secondProduct.StockQuantity);
            Assert.Empty(await context.Orders.ToListAsync());
        }

        [Fact]
        public async Task GetOrdersAsync_Should_Return_Only_Users_Orders()
        {
            await using var database = await CreateDatabaseAsync();
            var context = database.Context;

            await SeedOrderAsync(context, 1);
            await SeedOrderAsync(context, 2);

            var service = new OrderService(context);

            var result = await service.GetOrdersAsync(1);

            Assert.Single(result);
            Assert.Equal(7000m, result[0].TotalAmount);
        }

        [Fact]
        public async Task GetOrderByIdAsync_Should_Reject_Other_Users_Order()
        {
            await using var database = await CreateDatabaseAsync();
            var context = database.Context;

            var orderId = await SeedOrderAsync(context, 1);

            var service = new OrderService(context);

            var result = await service.GetOrderByIdAsync(2, orderId);

            Assert.Null(result);
        }

        [Fact]
        public async Task CancelOrderAsync_Should_Cancel_And_Restore_Stock()
        {
            await using var database = await CreateDatabaseAsync();
            var context = database.Context;

            var orderId = await SeedOrderAsync(context, 1);

            var product = await context.Products.FindAsync(1);
            product!.StockQuantity = 8;
            await context.SaveChangesAsync();

            var service = new OrderService(context);

            var result = await service.CancelOrderAsync(1, orderId);

            Assert.NotNull(result);
            Assert.Equal("Cancelled", result.Status);

            // Read fresh database value after ExecuteUpdateAsync.
            var updatedProduct = await context.Products
                .AsNoTracking()
                .FirstAsync(p => p.ProductId == 1);

            Assert.Equal(10, updatedProduct.StockQuantity);
        }

        [Fact]
        public async Task CancelOrderAsync_Should_Reject_Confirmed_Order()
        {
            await using var database = await CreateDatabaseAsync();
            var context = database.Context;

            var orderId = await SeedOrderAsync(
                context, 1, "Confirmed");

            var service = new OrderService(context);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.CancelOrderAsync(1, orderId));
        }

        [Fact]
        public async Task UpdateOrderStatusAsync_Should_Change_Confirmed_To_Shipped()
        {
            await using var database = await CreateDatabaseAsync();
            var context = database.Context;

            var orderId = await SeedOrderAsync(
                context, 1, "Confirmed");

            var service = new OrderService(context);

            var result = await service.UpdateOrderStatusAsync(
                orderId, "Shipped");

            Assert.NotNull(result);
            Assert.Equal("Shipped", result.Status);
        }

        [Fact]
        public async Task UpdateOrderStatusAsync_Should_Reject_Invalid_Transition()
        {
            await using var database = await CreateDatabaseAsync();
            var context = database.Context;

            var orderId = await SeedOrderAsync(
                context, 1, "Pending");

            var service = new OrderService(context);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.UpdateOrderStatusAsync(orderId, "Shipped"));
        }
    }
}
