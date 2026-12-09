
using ECommerceAPI.Data;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ECommerceAPI.Tests
{
    public class AppDbContextTests
    {
        [Fact]
        public void DbContext_Should_Be_Created_Successfully()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var context = new AppDbContext(options);

            Assert.NotNull(context);
        }

        [Fact]
        public void DbContext_Should_Contain_Products_And_Categories()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var context = new AppDbContext(options);

            Assert.NotNull(context.Products);
            Assert.NotNull(context.Categories);
        }
    }
}
