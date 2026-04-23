using ABCOnlineShopping.DTOs.UserDTO;
using ABCOnlineShopping.Models;

namespace ABCOnlineShopping.Repositories.IRepository
{
    public interface IUserRepository
    {
        Task<User> LoginUserAsync(UserLoginDTO userLoginDto);
        Task<User> RegisterUserAsync(UserRegisterDTO userRegisterDto);
    }
}
