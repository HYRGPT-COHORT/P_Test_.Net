using ABCOnlineShopping.DBContext;
using ABCOnlineShopping.DTOs.OrderDTO;
using ABCOnlineShopping.Models;
using ABCOnlineShopping.Repositories.IRepository;
using Microsoft.EntityFrameworkCore;

namespace ABCOnlineShopping.Repositories.Repository
{
    public class OrderRepository : IOrderRepository
    {
        private readonly ShoppingDbContext _context;
        private readonly ILogger<OrderRepository> _logger;
        private readonly ICartRepository _cartRepository;
        
        public OrderRepository(ShoppingDbContext context, ILogger<OrderRepository> logger, ICartRepository cartRepository)
        {
            _context = context;
            _logger = logger;
            _cartRepository = cartRepository;
        }

        public async Task<OrderResponseDTO> CreateOrderAsync(int userId, CreateOrderDTO createOrderDTO)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Get cart items
                var cartSummary = await _cartRepository.GetCartByUserIdAsync(userId);
                if(cartSummary.Items == null || !cartSummary.Items.Any())
                {
                    _logger.LogWarning("User {UserId} attempted to create an order with an empty cart.", userId);
                    throw new InvalidOperationException("Cart is empty. Cannot create order.");
                }
                // Validate and update product stock
                foreach(var cartItem in cartSummary.Items)
                {
                    var product = await _context.Products.FindAsync(cartItem.ProductId);
                    if(product == null)
                    {
                        _logger.LogWarning("Product {ProductId} not found for User {UserId}.", cartItem.ProductId, userId);
                        throw new KeyNotFoundException($"Product with ID {cartItem.ProductId} not found.");
                    }
                    if(product.AvailableQty < cartItem.Quantity)
                    {
                        _logger.LogWarning("Insufficient stock for Product {ProductId} for User {UserId}. Requested: {Requested}, Available: {Available}.", cartItem.ProductId, userId, cartItem.Quantity, product.AvailableQty);
                        throw new InvalidOperationException($"STOCK_CONFLICT:Insufficient stock for product {product.ProductName}. Requested: {cartItem.Quantity}, Available: {product.AvailableQty}.");
                    }
                    // Reduce stock
                    product.AvailableQty -= cartItem.Quantity;
                    _logger.LogInformation("Reduced stock for Product {ProductId} by {Quantity} for User {UserId}. New Available Qty: {AvailableQty}.", cartItem.ProductId, cartItem.Quantity, userId, product.AvailableQty);
                }
                await _context.SaveChangesAsync();


                // Create Order
                var order = new Order
                {
                    UserId = userId,
                    OrderDate = DateOnly.FromDateTime(DateTime.Now),
                    PaymentType = createOrderDTO.PaymentType,
                    TotalAmount = cartSummary.TotalAmount,
                };
                await _context.Orders.AddAsync(order);
                await _context.SaveChangesAsync();

                // Create OrderDetails from Cart Items
                var orderDetails = new List<OrderDetail>();
                foreach(var cartItem in cartSummary.Items)
                {
                    var orderDetail = new OrderDetail
                    {
                        OrderId = order.OrderId,
                        ProductId = cartItem.ProductId,
                        Quantity = cartItem.Quantity,
                        UnitPrice = cartItem.Price
                    };
                    orderDetails.Add(orderDetail);
                }
                await _context.OrderDetails.AddRangeAsync(orderDetails);
                await _context.SaveChangesAsync();

                // Clear Cart after successful order creation
                await _cartRepository.ClearCartAsync(userId);
                await transaction.CommitAsync();
                _logger.LogInformation("Order {OrderId} created successfully for User {UserId}.", order.OrderId, userId);

                // Return order response
                return new OrderResponseDTO
                {
                    OrderId = order.OrderId,
                    OrderDate = order.OrderDate,
                    PaymentType = order.PaymentType,
                    TotalAmount = order.TotalAmount,
                    OrderDetails = orderDetails.Select(od => new OrderDetailResponseDTO
                    {
                        OrderDetailId = od.OrderDetailId,
                        ProductId = od.ProductId,
                        ProductName = cartSummary.Items.First(ci => ci.ProductId == od.ProductId).ProductName,
                        Quantity = od.Quantity,
                        UnitPrice = od.UnitPrice,
                        LineTotal = od.Quantity * od.UnitPrice
                    }).ToList()
                };
            }
            catch(Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error occurred while creating order for User {UserId}.", userId);
                throw;
            }
        }

        public async Task<IEnumerable<OrderResponseDTO>> GetOrdersByUserIdAsync(int userId)
        {
            try
            {
                var orders = await _context.Orders
                    .Include(o => o.OrderDetails)
                        .ThenInclude(od => od.Product)
                    .Where(o => o.UserId == userId)
                    .OrderByDescending(o => o.OrderDate)
                    .Select(o => new OrderResponseDTO
                    {
                        OrderId = o.OrderId,
                        OrderDate = o.OrderDate,
                        PaymentType = o.PaymentType,
                        TotalAmount = o.TotalAmount,
                        OrderDetails = o.OrderDetails.Select(od => new OrderDetailResponseDTO
                        {
                            OrderDetailId = od.OrderDetailId,
                            ProductId = od.ProductId,
                            ProductName = od.Product.ProductName,
                            Quantity = od.Quantity,
                            UnitPrice = od.UnitPrice,
                            LineTotal = od.Quantity * od.UnitPrice
                        }).ToList()
                    })
                    .ToListAsync();

                return orders;
            } catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving orders for User {UserId}.", userId);
                throw;
            }
        }

        public async Task<OrderResponseDTO> GetOrderByIdAsync(int userId, int orderId)
        {
            try
            {
                var order = await _context.Orders
                    .Include(o => o.OrderDetails)
                        .ThenInclude(od => od.Product)
                    .Where(o => o.UserId == userId && o.OrderId == orderId)
                    .Select(o => new OrderResponseDTO
                    {
                        OrderId = o.OrderId,
                        OrderDate = o.OrderDate,
                        PaymentType = o.PaymentType,
                        TotalAmount = o.TotalAmount,
                        OrderDetails = o.OrderDetails.Select(od => new OrderDetailResponseDTO
                        {
                            OrderDetailId = od.OrderDetailId,
                            ProductId = od.ProductId,
                            ProductName = od.Product.ProductName,
                            Quantity = od.Quantity,
                            UnitPrice = od.UnitPrice,
                            LineTotal = od.Quantity * od.UnitPrice
                        }).ToList()
                    })
                    .FirstOrDefaultAsync();
                if (order == null)
                {
                    _logger.LogWarning("Order {OrderId} not found for User {UserId}.", orderId, userId);
                    throw new KeyNotFoundException("Order not found.");
                }
                return order;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving order {OrderId} for User {UserId}.", orderId, userId);
                throw;
            }
        }
    }
}
