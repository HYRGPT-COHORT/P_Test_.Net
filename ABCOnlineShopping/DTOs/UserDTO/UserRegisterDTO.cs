using System.ComponentModel.DataAnnotations;

namespace ABCOnlineShopping.DTOs.UserDTO
{
    public class UserRegisterDTO
    {
        private string _userName;
        private string _email;
        private string _mobile;

        [Required, StringLength(100)]
        public string UserName 
        { 
            get => _userName; 
            set => _userName = value?.Trim(); 
        }
        [Required, EmailAddress]
        public string Email 
        { 
            get => _email; 
            set => _email = value?.Replace(" ", ""); 
        }
        [Required, StringLength(100, MinimumLength = 8)]
        public string Password { get; set; }
        [Required]
        [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Please enter a valid 10-digit Indian mobile number")]
        public string Mobile 
        { 
            get => _mobile; 
            set => _mobile = value?.Replace(" ", ""); 
        }
    }
}
