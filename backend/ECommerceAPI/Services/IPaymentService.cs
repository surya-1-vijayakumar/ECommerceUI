
using ECommerceAPI.DTOs;

namespace ECommerceAPI.Services
{
    public interface IPaymentService
    {
        Task<PaymentResponseDto> ProcessPaymentAsync(
            int userId, CreatePaymentDto dto);

        Task<PaymentResponseDto?> GetPaymentByOrderIdAsync(
            int userId, int orderId);
    }
}
