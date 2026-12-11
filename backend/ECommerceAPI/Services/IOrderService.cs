
using ECommerceAPI.DTOs;

namespace ECommerceAPI.Services
{
    public interface IOrderService
    {
        Task<OrderResponseDto> CheckoutAsync(
            int userId,
            CreateOrderDto dto);

        Task<List<OrderResponseDto>> GetOrdersAsync(
            int userId);

        Task<OrderResponseDto?> GetOrderByIdAsync(
            int userId,
            int orderId);

        Task<OrderResponseDto?> CancelOrderAsync(
            int userId,
            int orderId);

        Task<OrderResponseDto?> UpdateOrderStatusAsync(
            int orderId,
            string status);
    }
}
