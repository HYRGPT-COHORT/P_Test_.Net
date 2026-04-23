using ABCOnlineShopping.DTOs.CartDTO;
using ABCOnlineShopping.Exceptions;
using ABCOnlineShopping.Repositories.IRepository;
using Microsoft.AspNetCore.Mvc;

namespace ABCOnlineShopping.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        public readonly ICartRepository _cartRepository;
        public readonly ILogger<CartController> _logger;

        public CartController(ICartRepository cartRepository, ILogger<CartController> logger)
        {
            _cartRepository = cartRepository;
            _logger = logger;
        }

        
        // POST: api/Cart/{userId}
        [HttpPost("{userId}")]
        public async Task<IActionResult> AddToCart(int userId, [FromBody] AddToCartDTO addToCartDTO)
        {
            if(userId <= 0)
            {
                throw new BadRequestException("User ID must be greater than 0");
            }
            
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            
            var cartItem = await _cartRepository.AddToCartAsync(userId, addToCartDTO);
            return Ok(cartItem);
        }

        // GET: api/Cart/{userId}
        [HttpGet("{userId}")]
        public async Task<IActionResult> GetCart(int userId)
        {
            if(userId <= 0)
            {
                throw new BadRequestException("User ID must be greater than 0");
            }
            
            var cartSummary = await _cartRepository.GetCartByUserIdAsync(userId);
            return Ok(cartSummary);
        }

        // PUT : api/Cart/{userId}/{cartItemId}
        [HttpPut("{userId}/{cartItemId}")]
        public async Task<IActionResult> UpdateCartItem(int userId, int cartItemId, [FromBody] UpdateCartItemDTO updateCartItemDTO)
        {
            if (userId <= 0 || cartItemId <= 0)
            {
                throw new BadRequestException("User ID and Cart Item ID must be greater than 0");
            }
            
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            
            var updatedCartItem = await _cartRepository.UpdateCartItemAsync(userId, cartItemId, updateCartItemDTO);
            return Ok(updatedCartItem);
        }

        // DELETE : api/Cart/{userId}/{cartItemId}
        [HttpDelete("{userId}/{cartItemId}")]
        public async Task<IActionResult> RemoveFromCart(int userId, int cartItemId)
        {
            if(userId <= 0 || cartItemId <= 0)
            {
                throw new BadRequestException("User ID and Cart Item ID must be greater than 0");
            }
            
            var result = await _cartRepository.RemoveFromCartAsync(userId, cartItemId);
            
            if (!result)
            {
                throw new NotFoundException($"Cart item with ID {cartItemId} not found for user {userId}");
            }
            
            return Ok();
        }

        // DELETE : api/Cart/{userId}/clear
        [HttpDelete("{userId}/clear")]
        public async Task<IActionResult> ClearCart(int userId)
        {
            if(userId <= 0)
            {
                throw new BadRequestException("User ID must be greater than 0");
            }
            
            await _cartRepository.ClearCartAsync(userId);
            return Ok();
        }
    }
}
