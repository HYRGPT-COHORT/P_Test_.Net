namespace ABCOnlineShopping.DTOs.CartDTO
{
    public class CartSummaryDTO
    {
        public int TotalItems { get; set; }
        public decimal TotalAmount { get; set; }
        public List<CartItemResponseDTO> Items { get; set; }
    }
}
