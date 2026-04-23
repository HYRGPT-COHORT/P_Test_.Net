namespace ABCOnlineShopping.DTOs.ProductDTO
{
    public class ProductResponseDTO
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string? Description { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public decimal Price { get; set; }
        public int AvailableQty { get; set; }
        public string? ProductURL { get; set; }
    }
}
