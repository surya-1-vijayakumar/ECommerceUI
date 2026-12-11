
using ECommerceAPI.Data;
using ECommerceAPI.DTOs;
using ECommerceAPI.Models;
using ECommerceAPI.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ECommerceAPI.Tests.Services
{
    public class PaymentServiceTests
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

            database.Context.Users.AddRange(
                new User
                {
                    UserId = 1,
                    Name = "Test User",
                    Email = "test@example.com",
                    PasswordHash = "test-hash"
                },
                new User
                {
                    UserId = 2,
                    Name = "Another User",
                    Email = "another@example.com",
                    PasswordHash = "test-hash"
                });

            await database.Context.SaveChangesAsync();

            return database;
        }

        private async Task<int> SeedOrderAsync(
            AppDbContext context,
            int userId = 1,
            string status = "Pending")
        {
            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                TotalAmount = 7000m,
                Status = status,
                ShippingAddress = "Madurai, Tamil Nadu"
            };

            context.Orders.Add(order);

            await context.SaveChangesAsync();

            return order.OrderId;
        }

        [Fact]
        public async Task ProcessPaymentAsync_Should_Process_Successful_Payment()
        {
            await using var database = await CreateDatabaseAsync();
            var context = database.Context;

            var orderId = await SeedOrderAsync(context);

            var service = new PaymentService(context);

            var result = await service.ProcessPaymentAsync(
                1,
                new CreatePaymentDto
                {
                    OrderId = orderId,
                    PaymentMethod = "UPI"
                });

            Assert.Equal(orderId, result.OrderId);
            Assert.Equal(7000m, result.Amount);
            Assert.Equal("UPI", result.PaymentMethod);
            Assert.Equal("Success", result.PaymentStatus);

            var order = await context.Orders.FindAsync(orderId);

            Assert.Equal("Confirmed", order!.Status);
            Assert.Single(await context.Payments.ToListAsync());
        }

        [Fact]
        public async Task ProcessPaymentAsync_Should_Reject_Invalid_Payment_Method()
        {
            await using var database = await CreateDatabaseAsync();
            var context = database.Context;

            var orderId = await SeedOrderAsync(context);

            var service = new PaymentService(context);

            await Assert.ThrowsAsync<ArgumentException>(() =>
                service.ProcessPaymentAsync(
                    1,
                    new CreatePaymentDto
                    {
                        OrderId = orderId,
                        PaymentMethod = "Bitcoin"
                    }));

            Assert.Empty(await context.Payments.ToListAsync());
        }

        [Fact]
        public async Task ProcessPaymentAsync_Should_Reject_Other_Users_Order()
        {
            await using var database = await CreateDatabaseAsync();
            var context = database.Context;

            var orderId = await SeedOrderAsync(context, 1);

            var service = new PaymentService(context);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.ProcessPaymentAsync(
                    2,
                    new CreatePaymentDto
                    {
                        OrderId = orderId,
                        PaymentMethod = "Card"
                    }));

            Assert.Empty(await context.Payments.ToListAsync());
        }

        [Fact]
        public async Task ProcessPaymentAsync_Should_Reject_Cancelled_Order()
        {
            await using var database = await CreateDatabaseAsync();
            var context = database.Context;

            var orderId = await SeedOrderAsync(
                context, 1, "Cancelled");

            var service = new PaymentService(context);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.ProcessPaymentAsync(
                    1,
                    new CreatePaymentDto
                    {
                        OrderId = orderId,
                        PaymentMethod = "UPI"
                    }));

            Assert.Empty(await context.Payments.ToListAsync());
        }

        [Fact]
        public async Task ProcessPaymentAsync_Should_Reject_Duplicate_Payment()
        {
            await using var database = await CreateDatabaseAsync();
            var context = database.Context;

            var orderId = await SeedOrderAsync(context);

            var service = new PaymentService(context);

            await service.ProcessPaymentAsync(
                1,
                new CreatePaymentDto
                {
                    OrderId = orderId,
                    PaymentMethod = "UPI"
                });

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.ProcessPaymentAsync(
                    1,
                    new CreatePaymentDto
                    {
                        OrderId = orderId,
                        PaymentMethod = "Card"
                    }));

            Assert.Single(await context.Payments.ToListAsync());
        }

        [Fact]
        public async Task GetPaymentByOrderIdAsync_Should_Return_Payment()
        {
            await using var database = await CreateDatabaseAsync();
            var context = database.Context;

            var orderId = await SeedOrderAsync(context);

            var service = new PaymentService(context);

            await service.ProcessPaymentAsync(
                1,
                new CreatePaymentDto
                {
                    OrderId = orderId,
                    PaymentMethod = "Card"
                });

            var result = await service.GetPaymentByOrderIdAsync(
                1, orderId);

            Assert.NotNull(result);
            Assert.Equal(orderId, result.OrderId);
            Assert.Equal(7000m, result.Amount);
            Assert.Equal("Card", result.PaymentMethod);
        }

        [Fact]
        public async Task GetPaymentByOrderIdAsync_Should_Reject_Other_Users_Order()
        {
            await using var database = await CreateDatabaseAsync();
            var context = database.Context;

            var orderId = await SeedOrderAsync(context, 1);

            var service = new PaymentService(context);

            await service.ProcessPaymentAsync(
                1,
                new CreatePaymentDto
                {
                    OrderId = orderId,
                    PaymentMethod = "Cash"
                });

            var result = await service.GetPaymentByOrderIdAsync(
                2, orderId);

            Assert.Null(result);
        }
    }
}
