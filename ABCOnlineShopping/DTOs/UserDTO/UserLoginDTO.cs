using System.ComponentModel.DataAnnotations;

namespace ABCOnlineShopping.DTOs.UserDTO
{
    public class UserLoginDTO
    {
        private string _email;

        [Required, EmailAddress]
        public string Email 
        { 
            get => _email; 
            set => _email = value?.Replace(" ", ""); 
        }
        [Required, StringLength(100, MinimumLength = 8)]
        public string Password { get; set; }
    }
}
