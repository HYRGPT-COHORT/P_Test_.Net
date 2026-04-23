using ABCOnlineShopping.DBContext;
using ABCOnlineShopping.Models;
using ABCOnlineShopping.Repositories.IRepository;
using Microsoft.EntityFrameworkCore;

namespace ABCOnlineShopping.Repositories.Repository
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ShoppingDbContext _context;

        public CategoryRepository(ShoppingDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
        {
            return await _context.Categories.ToListAsync();
        }

        public async Task<Category> GetCategoryByIdAsync(int id)
        {
            return await _context.Categories.FindAsync(id);
        }
    }
}
