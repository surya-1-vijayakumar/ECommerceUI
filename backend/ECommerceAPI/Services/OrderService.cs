
using ECommerceAPI.Data;
using ECommerceAPI.DTOs;
using ECommerceAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceAPI.Services
{
    public class OrderService : IOrderService
    {
        private readonly AppDbContext _context;

        public OrderService(AppDbContext context)
        {
            _context = context;
        }

        // CHECKOUT
        public async Task<OrderResponseDto> CheckoutAsync(
            int userId, CreateOrderDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.ShippingAddress))
                throw new ArgumentException("Shipping address is required.");

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var cart = await _context.Carts
                    .AsNoTracking()
                    .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Product)
                    .FirstOrDefaultAsync(c => c.UserId == userId);

                if (cart == null || !cart.CartItems.Any())
                    throw new InvalidOperationException("Your cart is empty.");

                decimal totalAmount = 0;

                var order = new Order
                {
                    UserId = userId,
                    OrderDate = DateTime.UtcNow,
                    Status = "Pending",
                    ShippingAddress = dto.ShippingAddress
                };

                foreach (var cartItem in cart.CartItems)
                {
                    var product = cartItem.Product;

                    if (!product.IsActive)
                        throw new InvalidOperationException(
                            $"{product.ProductName} is unavailable.");

                    if (cartItem.Quantity <= 0)
                        throw new InvalidOperationException(
                            "Invalid cart quantity.");

                    decimal subTotal =
                        product.Price * cartItem.Quantity;

                    int rowsUpdated = await _context.Products
                        .Where(p =>
                            p.ProductId == product.ProductId &&
                            p.IsActive &&
                            p.StockQuantity >= cartItem.Quantity)
                        .ExecuteUpdateAsync(setters =>
                            setters.SetProperty(
                                p => p.StockQuantity,
                                p => p.StockQuantity - cartItem.Quantity));

                    if (rowsUpdated == 0)
                        throw new InvalidOperationException(
                            $"Insufficient stock or unavailable product: {product.ProductName}.");

                    order.OrderItems.Add(new OrderItem
                    {
                        ProductId = product.ProductId,
                        ProductName = product.ProductName,
                        UnitPrice = product.Price,
                        Quantity = cartItem.Quantity,
                        SubTotal = subTotal
                    });

                    totalAmount += subTotal;
                }

                order.TotalAmount = totalAmount;

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                await _context.CartItems
                    .Where(ci => ci.CartId == cart.CartId)
                    .ExecuteDeleteAsync();

                await transaction.CommitAsync();

                return MapToResponse(order);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // GET ALL ORDERS FOR A USER
        public async Task<List<OrderResponseDto>> GetOrdersAsync(int userId)
        {
            var orders = await _context.Orders
                .AsNoTracking()
                .Include(o => o.OrderItems)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return orders.Select(MapToResponse).ToList();
        }

        // GET SINGLE ORDER
        public async Task<OrderResponseDto?> GetOrderByIdAsync(
            int userId, int orderId)
        {
            var order = await _context.Orders
                .AsNoTracking()
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o =>
                    o.OrderId == orderId &&
                    o.UserId == userId);

            if (order == null)
                return null;

            return MapToResponse(order);
        }

        // CANCEL ORDER AND RESTORE STOCK
        public async Task<OrderResponseDto?> CancelOrderAsync(
            int userId, int orderId)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var order = await _context.Orders
                    .Include(o => o.OrderItems)
                    .FirstOrDefaultAsync(o =>
                        o.OrderId == orderId &&
                        o.UserId == userId);

                if (order == null)
                    return null;

                if (order.Status != "Pending")
                    throw new InvalidOperationException(
                        "Only pending orders can be cancelled.");

                bool paymentExists = await _context.Payments
                    .AnyAsync(p => p.OrderId == orderId);

                if (paymentExists)
                    throw new InvalidOperationException(
                        "An order with a payment record cannot be cancelled.");

                foreach (var item in order.OrderItems)
                {
                    await _context.Products
                        .Where(p => p.ProductId == item.ProductId)
                        .ExecuteUpdateAsync(setters =>
                            setters.SetProperty(
                                p => p.StockQuantity,
                                p => p.StockQuantity + item.Quantity));
                }

                order.Status = "Cancelled";

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return MapToResponse(order);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // ADMIN: UPDATE ORDER STATUS
        public async Task<OrderResponseDto?> UpdateOrderStatusAsync(
            int orderId, string status)
        {
            if (string.IsNullOrWhiteSpace(status))
                throw new ArgumentException(
                    "Order status is required.");

            status = status.Trim();

            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);

            if (order == null)
                return null;

            var allowedTransitions = new Dictionary<string, string[]>
            {
                ["Confirmed"] = new[] { "Shipped" },
                ["Shipped"] = new[] { "Delivered" }
            };

            if (!allowedTransitions.TryGetValue(
                    order.Status, out var nextStatuses) ||
                !nextStatuses.Contains(
                    status, StringComparer.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    $"Cannot change order status from {order.Status} to {status}.");
            }

            order.Status = status;

            await _context.SaveChangesAsync();

            return MapToResponse(order);
        }

        // MAP ENTITY TO DTO
        private static OrderResponseDto MapToResponse(Order order)
        {
            return new OrderResponseDto
            {
                OrderId = order.OrderId,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                ShippingAddress = order.ShippingAddress,

                OrderItems = order.OrderItems.Select(item =>
                    new OrderItemResponseDto
                    {
                        ProductId = item.ProductId,
                        ProductName = item.ProductName,
                        UnitPrice = item.UnitPrice,
                        Quantity = item.Quantity,
                        SubTotal = item.SubTotal
                    }).ToList()
            };
        }
    }
}
