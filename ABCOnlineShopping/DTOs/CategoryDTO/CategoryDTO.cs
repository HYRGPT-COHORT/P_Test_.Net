using System.ComponentModel.DataAnnotations;

namespace ABCOnlineShopping.DTOs.CategoryDTO
{
    public class CategoryDTO
    {
        [Required, MaxLength(120)]
        public string CategoryName { get; set; }
    }
}
