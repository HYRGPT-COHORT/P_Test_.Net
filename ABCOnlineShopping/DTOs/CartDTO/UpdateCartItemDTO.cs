using System.ComponentModel.DataAnnotations;

namespace ABCOnlineShopping.DTOs.CartDTO
{
    public class UpdateCartItemDTO
    {
        [Required, Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }
    }
}
