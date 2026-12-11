
using ECommerceAPI.Data;
using ECommerceAPI.DTOs;
using ECommerceAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceAPI.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly AppDbContext _context;

        public PaymentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PaymentResponseDto> ProcessPaymentAsync(
            int userId, CreatePaymentDto dto)
        {
            var order = await _context.Orders
                .FirstOrDefaultAsync(o =>
                    o.OrderId == dto.OrderId &&
                    o.UserId == userId);

            if (order == null)
                throw new InvalidOperationException("Order not found.");

            if (order.Status == "Cancelled")
                throw new InvalidOperationException(
                    "Cannot pay for a cancelled order.");

            var existingPayment = await _context.Payments
                .FirstOrDefaultAsync(p => p.OrderId == dto.OrderId);

            if (existingPayment != null)
                throw new InvalidOperationException(
                    "Payment already exists for this order.");

            var paymentMethod = dto.PaymentMethod?.Trim();

            var allowedMethods = new[] { "UPI", "Card", "Cash" };

            if (string.IsNullOrWhiteSpace(paymentMethod) ||
                !allowedMethods.Contains(
                    paymentMethod,
                    StringComparer.OrdinalIgnoreCase))
            {
                throw new ArgumentException("Invalid payment method.");
            }

            var payment = new Payment
            {
                OrderId = order.OrderId,
                Amount = order.TotalAmount,
                PaymentMethod = paymentMethod,
                PaymentStatus = "Success"
            };

            _context.Payments.Add(payment);
            order.Status = "Confirmed";

            await _context.SaveChangesAsync();

            return MapToResponse(payment);
        }

        public async Task<PaymentResponseDto?> GetPaymentByOrderIdAsync(
            int userId, int orderId)
        {
            var order = await _context.Orders
                .AsNoTracking()
                .FirstOrDefaultAsync(o =>
                    o.OrderId == orderId &&
                    o.UserId == userId);

            if (order == null)
                return null;

            var payment = await _context.Payments
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.OrderId == orderId);

            return payment == null ? null : MapToResponse(payment);
        }

        private static PaymentResponseDto MapToResponse(Payment payment)
        {
            return new PaymentResponseDto
            {
                PaymentId = payment.PaymentId,
                OrderId = payment.OrderId,
                Amount = payment.Amount,
                PaymentMethod = payment.PaymentMethod,
                PaymentStatus = payment.PaymentStatus
            };
        }
    }
}
