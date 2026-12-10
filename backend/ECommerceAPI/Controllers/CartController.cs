
using ECommerceAPI.DTOs;
using ECommerceAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ECommerceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Customer")]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        private int GetUserId()
        {
            return int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!
            );
        }

        // GET: api/cart
        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var cart = await _cartService.GetCartAsync(GetUserId());
            return Ok(cart);
        }

        // POST: api/cart
        [HttpPost]
        public async Task<IActionResult> AddToCart(AddToCartDto dto)
        {
            await _cartService.AddToCartAsync(GetUserId(), dto);

            return Ok(new
            {
                message = "Product added to cart successfully."
            });
        }

        // PUT: api/cart/items/{cartItemId}
        [HttpPut("items/{cartItemId}")]
        public async Task<IActionResult> UpdateCartItem(
            int cartItemId,
            UpdateCartItemDto dto)
        {
            await _cartService.UpdateCartItemAsync(
                GetUserId(), cartItemId, dto);

            return Ok(new
            {
                message = "Cart quantity updated successfully."
            });
        }

        // DELETE: api/cart/items/{cartItemId}
        [HttpDelete("items/{cartItemId}")]
        public async Task<IActionResult> RemoveCartItem(int cartItemId)
        {
            await _cartService.RemoveCartItemAsync(
                GetUserId(), cartItemId);

            return Ok(new
            {
                message = "Product removed from cart successfully."
            });
        }

        // DELETE: api/cart/clear
        [HttpDelete("clear")]
        public async Task<IActionResult> ClearCart()
        {
            await _cartService.ClearCartAsync(GetUserId());

            return Ok(new
            {
                message = "Cart cleared successfully."
            });
        }
    }
}
