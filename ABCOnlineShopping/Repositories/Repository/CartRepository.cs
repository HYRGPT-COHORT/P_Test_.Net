using ABCOnlineShopping.DBContext;
using ABCOnlineShopping.DTOs.CartDTO;
using ABCOnlineShopping.Models;
using ABCOnlineShopping.Repositories.IRepository;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace ABCOnlineShopping.Repositories.Repository
{
    public class CartRepository : ICartRepository
    {
        private readonly ShoppingDbContext _context;
        private readonly ILogger<CartRepository> _logger;
        private readonly IMapper _mapper;

        public CartRepository(ShoppingDbContext context, ILogger<CartRepository> logger, IMapper mapper)
        {
            _context = context;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<CartItemResponseDTO> AddToCartAsync(int userId, AddToCartDTO addToCartDTO)
        {
            try
            {
                var product = await _context.Products.FindAsync(addToCartDTO.ProductId);
                if (product == null)
                {
                    _logger.LogWarning("Product with ID {ProductId} not found.", addToCartDTO.ProductId);
                    throw new KeyNotFoundException($"Product with ID {addToCartDTO.ProductId} not found.");
                }
                if (product.AvailableQty < addToCartDTO.Quantity)
                {
                    _logger.LogWarning("Insufficient stock for product: {ProductId}", addToCartDTO.ProductId);
                    throw new InvalidOperationException($"Only {product.AvailableQty} items are available in stock.");
                }
                var existingCartItem = await _context.CartItems
                    .Include(c => c.Product)
                    .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == addToCartDTO.ProductId);
                if (existingCartItem != null)
                {
                    existingCartItem.Quantity += addToCartDTO.Quantity;
                    if (product.AvailableQty < existingCartItem.Quantity)
                    {
                        throw new InvalidOperationException($"Only {product.AvailableQty} items are available in stock.");
                    }
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("Updated quantity for product {ProductId} in user {UserId}'s cart.", addToCartDTO.ProductId, userId);
                    return _mapper.Map<CartItemResponseDTO>(existingCartItem);
                }
                var cartItem = new CartItem
                {
                    UserId = userId,
                    ProductId = addToCartDTO.ProductId,
                    Quantity = addToCartDTO.Quantity
                };
                await _context.CartItems.AddAsync(cartItem);
                await _context.SaveChangesAsync();

                await _context.Entry(cartItem).Reference(c => c.Product).LoadAsync();

                _logger.LogInformation("Added product {ProductId} to user {UserId}'s cart.", addToCartDTO.ProductId, userId);

                return _mapper.Map<CartItemResponseDTO>(cartItem);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding product {ProductId} to user {UserId}'s cart.", addToCartDTO.ProductId, userId);
                throw;
            }
        }

        public async Task<CartSummaryDTO> GetCartByUserIdAsync(int userId)
        {
            try
            {
                var cartItems = await _context.CartItems
                    .Include(c => c.Product)
                    .Where(c => c.UserId == userId)
                    .Select(c => new CartItemResponseDTO
                    {
                        CartItemId = c.CartItemId,
                        ProductId = c.ProductId,
                        ProductName = c.Product.ProductName,
                        ProductURL = c.Product.ProductURL,
                        Price = c.Product.Price,
                        Quantity = c.Quantity,
                        SubTotal = c.Product.Price * c.Quantity
                    })
                    .ToListAsync();
                var summary = new CartSummaryDTO
                {
                    TotalItems = cartItems.Sum(c => c.Quantity),
                    TotalAmount = cartItems.Sum(c => c.SubTotal),
                    Items = cartItems
                };
                return summary;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occured while getting cart");
                throw;
            }
        }

        public async Task<bool> RemoveFromCartAsync(int userId, int cartItemId)
        {
            try
            {
                var cartItem = await _context.CartItems
                    .FirstOrDefaultAsync(c => c.CartItemId == cartItemId && c.UserId == userId);
                if (cartItem == null)
                {
                    _logger.LogWarning("Cart item with ID {CartItemId} not found for user {UserId}.", cartItemId, userId);
                    return false;
                }

                _context.CartItems.Remove(cartItem);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Removed cart item {CartItemId} for user {UserId}.", cartItemId, userId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing cart item {CartItemId} for user {UserId}.", cartItemId, userId);
                throw;
            }
        }

        public async Task<CartItemResponseDTO> UpdateCartItemAsync(int userId, int cartItemId, UpdateCartItemDTO updateCartItemDTO)
        {
            try
            {
                var cartItem = await _context.CartItems
                    .Include(c => c.Product)
                    .FirstOrDefaultAsync(c => c.CartItemId == cartItemId && c.UserId == userId);
                if (cartItem == null)
                {
                    _logger.LogWarning("Cart item with ID {CartItemId} not found for user {UserId}.", cartItemId, userId);
                    throw new KeyNotFoundException($"Cart item with ID {cartItemId} not found for user {userId}.");
                }
                if (cartItem.Product.AvailableQty < updateCartItemDTO.Quantity)
                {
                    _logger.LogWarning("Insufficient stock for product: {ProductId}", cartItem.ProductId);
                    throw new InvalidOperationException($"Only {cartItem.Product.AvailableQty} items are available in stock.");
                }

                cartItem.Quantity = updateCartItemDTO.Quantity;
                await _context.SaveChangesAsync();
                _logger.LogInformation("Updated cart item {CartItemId} for user {UserId}.", cartItemId, userId);

                return _mapper.Map<CartItemResponseDTO>(cartItem);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating cart item {CartItemId} for user {UserId}.", cartItemId, userId);
                throw;
            }
        }

        public async Task<bool> ClearCartAsync(int userId)
        {
            try
            {
                var cartItems = await _context.CartItems.Where(c => c.UserId == userId).ToListAsync();
                if (!cartItems.Any())
                {
                    return true; // Cart is already empty
                }
                _context.CartItems.RemoveRange(cartItems);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Cleared cart for user {UserId}.", userId);
                return true;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error clearing cart for user {UserId}.", userId);
                throw;
            }
        }
    }
}
