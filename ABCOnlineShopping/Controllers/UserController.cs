using ABCOnlineShopping.DTOs.UserDTO;
using ABCOnlineShopping.Exceptions;
using ABCOnlineShopping.Repositories.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ABCOnlineShopping.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly ILogger<UserController> _logger;

        public UserController(IUserRepository userRepository, ILogger<UserController> logger)
        {
            _userRepository = userRepository;
            _logger = logger;
        }

        // POST: api/User/register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserRegisterDTO userRegisterDto)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            
            var user = await _userRepository.RegisterUserAsync(userRegisterDto);
            return Ok(new 
            { 
                userId = user.UserId,
                userName = user.UserName,
                email = user.Email,
                mobile = user.Mobile
            });
        }

        // POST: api/User/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginDTO userLoginDto)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            
            var user = await _userRepository.LoginUserAsync(userLoginDto);
            
            if (user == null)
            {
                throw new UnauthorizedAppException("Invalid email or password");
            }
            
            return Ok(new
            {
                userId = user.UserId,
                userName = user.UserName,
                email = user.Email
            });
        }
    }
}
