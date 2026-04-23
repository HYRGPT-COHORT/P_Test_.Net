using ABCOnlineShopping.DTOs.OrderDTO;

namespace ABCOnlineShopping.Repositories.IRepository
{
    public interface IOrderRepository
    {
        // Create Order - Place a new order for a user
        Task<OrderResponseDTO> CreateOrderAsync(int userId, CreateOrderDTO createOrderDTO);

        // Order History - Get all orders for a specific user
        Task<IEnumerable<OrderResponseDTO>> GetOrdersByUserIdAsync(int userId);

        // Order Details - Get details of a specific order by order ID
        Task<OrderResponseDTO> GetOrderByIdAsync(int userId, int orderId);
    }
}
