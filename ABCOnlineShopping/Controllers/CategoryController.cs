using ABCOnlineShopping.Exceptions;
using ABCOnlineShopping.Repositories.IRepository;
using Microsoft.AspNetCore.Mvc;

namespace ABCOnlineShopping.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly ILogger<CategoryController> _logger;

        public CategoryController(ICategoryRepository categoryRepository, ILogger<CategoryController> logger)
        {
            _categoryRepository = categoryRepository;
            _logger = logger;
        }

        // GET : api/Category
        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
        {
            var categories = await _categoryRepository.GetAllCategoriesAsync();
            return Ok(categories);
        }

        // GET : api/Category/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            if(id <= 0)
            {
                throw new BadRequestException("Category ID must be greater than 0");
            }
            
            var category = await _categoryRepository.GetCategoryByIdAsync(id);
            
            if (category == null)
            {
                throw new NotFoundException($"Category with ID {id} not found");
            }
            
            return Ok(category);
        }
    }
}
