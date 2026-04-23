using ABCOnlineShopping.DTOs.CartDTO;

namespace ABCOnlineShopping.Repositories.IRepository
{
    public interface ICartRepository
    {
        Task<CartItemResponseDTO> AddToCartAsync(int userId, AddToCartDTO addToCartDTO);
        Task<CartSummaryDTO> GetCartByUserIdAsync(int userId);
        Task<CartItemResponseDTO> UpdateCartItemAsync(int userId, int cartItemId, UpdateCartItemDTO updateCartItemDTO);
        Task<bool> RemoveFromCartAsync(int userId, int cartItemId);
        Task<bool> ClearCartAsync(int userId);
    }
}
