using ABCOnlineShopping.Helper;
using System.ComponentModel.DataAnnotations;

namespace ABCOnlineShopping.DTOs.OrderDTO
{
    public class CreateOrderDTO
    {
        [Required]
        [EnumDataType(typeof(PaymentType), ErrorMessage = "Invalid Payment type, Must be 1 (Credit Card) or 2 (Cash on delivery)")]
        public PaymentType PaymentType { get; set; }
    }
}
