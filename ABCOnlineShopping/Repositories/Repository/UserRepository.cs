using ABCOnlineShopping.DBContext;
using ABCOnlineShopping.DTOs.UserDTO;
using ABCOnlineShopping.Exceptions;
using ABCOnlineShopping.Models;
using ABCOnlineShopping.Repositories.IRepository;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace ABCOnlineShopping.Repositories.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly ShoppingDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<UserRepository> _logger;
        private readonly IConfiguration _configuration;

        public UserRepository(ShoppingDbContext context, IMapper mapper, ILogger<UserRepository> logger, IConfiguration configuration)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
            _configuration = configuration;
        }
        public async Task<User> LoginUserAsync(UserLoginDTO userLoginDto)
        {
            try
            {
                var emailExists = await _context.Users.AnyAsync(u => u.Email == userLoginDto.Email);
                if (!emailExists)
                {
                    _logger.LogWarning("Email not found: {Email}", userLoginDto.Email);
                    throw new NotFoundException("Email not found!");
                }
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userLoginDto.Email && u.Password == userLoginDto.Password);
                if (user == null)
                {
                    _logger.LogWarning("Invalid login attempt for email: {Email}", userLoginDto.Email);
                    return null;
                }
                _logger.LogInformation("User logged in successfully: {Email}", userLoginDto.Email);
                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while logging in user");
                throw;
            }
        }

        public async Task<User> RegisterUserAsync(UserRegisterDTO userRegisterDto)
        {
            try
            {
                var emailExists = await _context.Users.AnyAsync(u => u.Email == userRegisterDto.Email);
                if (emailExists)
                {
                    _logger.LogWarning("Email already exists: {Email}", userRegisterDto.Email);
                    throw new InvalidOperationException("Email already exists");
                }

                var mobileExists = await _context.Users.AnyAsync(u => u.Mobile == userRegisterDto.Mobile);
                if (mobileExists)
                {
                    _logger.LogWarning("Mobile number already exists: {Mobile}", userRegisterDto.Mobile);
                    throw new InvalidOperationException("Mobile number already exists");
                }

                var user = _mapper.Map<User>(userRegisterDto);
                await _context.Users.AddAsync(user);
                await _context.SaveChangesAsync();

                _logger.LogInformation("User registered successfully: {Email}", user.Email);
                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while registering user");
                throw;
            }
        }
    }
}
