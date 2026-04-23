using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ABCOnlineShopping.Models
{
    [Index(nameof(ProductName), IsUnique = true)]
    public class Product
    {
        [Key]
        public int ProductId { get; set; }
        [Required, MaxLength(200)]
        public string ProductName { get; set; }
        [MaxLength(2000)]
        public string? Description { get; set; }
        // CategoryId as Foreign Key
        public int CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        public Category Category { get; set; }
        [Required, Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }
        [Required, Range(0, int.MaxValue, ErrorMessage = "Quantity cannot be negative")]
        public int AvailableQty { get; set; }
        [MaxLength(500)]
        public string? ProductURL { get; set; }
    }
}
