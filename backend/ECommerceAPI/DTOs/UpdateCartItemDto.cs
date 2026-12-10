
using System.ComponentModel.DataAnnotations;

namespace ECommerceAPI.DTOs
{
    public class UpdateCartItemDto
    {
        [Range(1, 100)]
        public int Quantity { get; set; }
    }
}
