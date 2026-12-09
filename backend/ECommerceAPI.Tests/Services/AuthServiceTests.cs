
using ECommerceAPI.Data;
using ECommerceAPI.DTOs;
using ECommerceAPI.Models;
using ECommerceAPI.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ECommerceAPI.Tests.Services
{
    public class AuthServiceTests
    {
        private static AppDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        // 1. Register New User
        [Fact]
        public async Task RegisterAsync_Should_Register_New_User()
        {
            using var context = CreateContext();

            var passwordHasher = new PasswordHasher<User>();
            var service = new AuthService(context, passwordHasher);

            var dto = new RegisterDto
            {
                Name = "Test Customer",
                Email = "test@example.com",
                Password = "Test@123"
            };

            var result = await service.RegisterAsync(dto);

            var user = await context.Users.FirstOrDefaultAsync(
                u => u.Email == dto.Email);

            Assert.Equal("Registration successful.", result);
            Assert.NotNull(user);
            Assert.Equal("Customer", user.Role);
            Assert.True(user.IsActive);
            Assert.NotEqual(dto.Password, user.PasswordHash);
        }

        // 2. Reject Duplicate Email
        [Fact]
        public async Task RegisterAsync_Should_Reject_Duplicate_Email()
        {
            using var context = CreateContext();

            context.Users.Add(new User
            {
                Name = "Existing User",
                Email = "test@example.com",
                PasswordHash = "existing-hash",
                Role = "Customer",
                IsActive = true
            });

            await context.SaveChangesAsync();

            var service = new AuthService(
                context,
                new PasswordHasher<User>());

            var dto = new RegisterDto
            {
                Name = "New User",
                Email = "test@example.com",
                Password = "Test@123"
            };

            var result = await service.RegisterAsync(dto);

            Assert.Equal("Email already registered.", result);
            Assert.Equal(1, await context.Users.CountAsync());
        }

        // 3. Login With Correct Credentials
        [Fact]
        public async Task LoginAsync_Should_Return_User_For_Valid_Credentials()
        {
            using var context = CreateContext();

            var passwordHasher = new PasswordHasher<User>();

            var user = new User
            {
                Name = "Test Customer",
                Email = "test@example.com",
                Role = "Customer",
                IsActive = true
            };

            user.PasswordHash = passwordHasher.HashPassword(
                user,
                "Test@123");

            context.Users.Add(user);
            await context.SaveChangesAsync();

            var service = new AuthService(context, passwordHasher);

            var dto = new LoginDto
            {
                Email = "test@example.com",
                Password = "Test@123"
            };

            var result = await service.LoginAsync(dto);

            Assert.NotNull(result);
            Assert.Equal("test@example.com", result.Email);
        }

        // 4. Reject Incorrect Password
        [Fact]
        public async Task LoginAsync_Should_Return_Null_For_Invalid_Password()
        {
            using var context = CreateContext();

            var passwordHasher = new PasswordHasher<User>();

            var user = new User
            {
                Name = "Test Customer",
                Email = "test@example.com",
                Role = "Customer",
                IsActive = true
            };

            user.PasswordHash = passwordHasher.HashPassword(
                user,
                "Test@123");

            context.Users.Add(user);
            await context.SaveChangesAsync();

            var service = new AuthService(context, passwordHasher);

            var dto = new LoginDto
            {
                Email = "test@example.com",
                Password = "WrongPassword"
            };

            var result = await service.LoginAsync(dto);

            Assert.Null(result);
        }

        // 5. Reject Inactive User
        [Fact]
        public async Task LoginAsync_Should_Return_Null_For_Inactive_User()
        {
            using var context = CreateContext();

            var passwordHasher = new PasswordHasher<User>();

            var user = new User
            {
                Name = "Inactive Customer",
                Email = "inactive@example.com",
                Role = "Customer",
                IsActive = false
            };

            user.PasswordHash = passwordHasher.HashPassword(
                user,
                "Test@123");

            context.Users.Add(user);
            await context.SaveChangesAsync();

            var service = new AuthService(context, passwordHasher);

            var dto = new LoginDto
            {
                Email = "inactive@example.com",
                Password = "Test@123"
            };

            var result = await service.LoginAsync(dto);

            Assert.Null(result);
        }
    }
}
