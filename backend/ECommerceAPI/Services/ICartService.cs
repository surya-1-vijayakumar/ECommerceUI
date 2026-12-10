
using ECommerceAPI.DTOs;

namespace ECommerceAPI.Services
{
    public interface ICartService
    {
        Task<List<CartItemResponseDto>> GetCartAsync(int userId);

        Task AddToCartAsync(int userId, AddToCartDto dto);

        Task UpdateCartItemAsync(
            int userId,
            int cartItemId,
            UpdateCartItemDto dto);

        Task RemoveCartItemAsync(int userId, int cartItemId);

        Task ClearCartAsync(int userId);
    }
}
