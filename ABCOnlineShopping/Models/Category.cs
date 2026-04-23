using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ABCOnlineShopping.Models
{
    [Index(nameof(CategoryName), IsUnique = true)]
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }
        [Required, MaxLength(120)]
        public string CategoryName { get; set; }

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
