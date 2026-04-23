using ABCOnlineShopping.DTOs.OrderDTO;
using ABCOnlineShopping.Exceptions;
using ABCOnlineShopping.Repositories.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ABCOnlineShopping.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ILogger<OrderController> _logger;

        public OrderController(IOrderRepository orderRepository, ILogger<OrderController> logger)
        {
            _orderRepository = orderRepository;
            _logger = logger;
        }

        // POST: api/Order/{userId}/checkout
        [HttpPost("{userId}/checkout")]
        public async Task<IActionResult> Checkout(int userId, [FromBody] CreateOrderDTO createOrderDTO)
        {
            if(userId <= 0)
            {
                throw new BadRequestException("User ID must be greater than 0");
            }
            
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            
            var order = await _orderRepository.CreateOrderAsync(userId, createOrderDTO);
            return Ok(order);
        }

        // [Authorize]
        // GET: api/Order/{userId}
        [HttpGet("{userId}")]
        public async Task<IActionResult> GetOrderHistory(int userId) 
        { 
            if(userId <= 0)
            {
                throw new BadRequestException("User ID must be greater than 0");
            }
            
            var orders = await _orderRepository.GetOrdersByUserIdAsync(userId);
            return Ok(orders);
        }

        // GET: api/Order/{userId}/{orderId}
        [HttpGet("{userId}/{orderId}")]
        public async Task<IActionResult> GetOrderDetails(int userId, int orderId)
        {
            if(userId <= 0 || orderId <= 0)
            {
                throw new BadRequestException("User ID and Order ID must be greater than 0");
            }
            
            var order = await _orderRepository.GetOrderByIdAsync(userId, orderId);
            return Ok(order);
        }   
    }
}
