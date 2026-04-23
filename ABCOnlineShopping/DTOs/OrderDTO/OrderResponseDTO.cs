using ABCOnlineShopping.Helper;

namespace ABCOnlineShopping.DTOs.OrderDTO
{
    public class OrderResponseDTO
    {
        public int OrderId { get; set; }
        public DateOnly OrderDate { get; set; }
        public PaymentType PaymentType { get; set; }
        public decimal TotalAmount { get; set; }
        public List<OrderDetailResponseDTO> OrderDetails { get; set; }
    }
}
