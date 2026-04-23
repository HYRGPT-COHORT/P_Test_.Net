using ABCOnlineShopping.Exceptions;
using ABCOnlineShopping.Repositories.IRepository;
using Microsoft.AspNetCore.Mvc;

namespace ABCOnlineShopping.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductRepository _productRepository;
        private readonly ILogger<ProductController> _logger;

        public ProductController(IProductRepository productRepository, ILogger<ProductController> logger)
        {
            _productRepository = productRepository;
            _logger = logger;
        }

        // GET : api/Product
        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _productRepository.GetAllProductsAsync();
            return Ok(products);
        }

        // GET : api/Product/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            if (id <= 0)
            {
                throw new BadRequestException("Product ID must be greater than 0");
            }
            
            var product = await _productRepository.GetProductByIdAsync(id);
            
            if (product == null)
            {
                throw new NotFoundException($"Product with ID {id} not found");
            }
            
            return Ok(product);
        }

        // GET : api/Product/search?name={name}
        [HttpGet("search")]
        public async Task<IActionResult> SearchProducts(string name)
        {
            var products = await _productRepository.SearchProductAsync(name);
            return Ok(products);
        }

        // GET : api/Product/category/{categoryId}
        [HttpGet("category/{categoryId}")]
        public async Task<IActionResult> GetProductsByCategory(int categoryId)
        {
            if(categoryId <= 0)
            {
                throw new BadRequestException("Category ID must be greater than 0");
            }
            
            var products = await _productRepository.GetProductsByCategoryAsync(categoryId);
            return Ok(products);
        }
    }
}
