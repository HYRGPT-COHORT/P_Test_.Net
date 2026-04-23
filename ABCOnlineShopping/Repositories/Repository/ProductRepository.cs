using ABCOnlineShopping.DBContext;
using ABCOnlineShopping.DTOs.ProductDTO;
using ABCOnlineShopping.Models;
using ABCOnlineShopping.Repositories.IRepository;
using Microsoft.EntityFrameworkCore;

namespace ABCOnlineShopping.Repositories.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly ShoppingDbContext _context;
        private readonly ILogger<ProductRepository> _logger;

        public ProductRepository(ShoppingDbContext context, ILogger<ProductRepository> logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task<IEnumerable<ProductResponseDTO>> GetAllProductsAsync()
        {
            try
            {
                return await _context.Products
                    .Include(p => p.Category)
                    .Select(p => new ProductResponseDTO
                    {
                        ProductId = p.ProductId,
                        ProductName = p.ProductName,
                        Description = p.Description,
                        CategoryId = p.CategoryId,
                        CategoryName = p.Category.CategoryName,
                        Price = p.Price,
                        AvailableQty = p.AvailableQty,
                        ProductURL = p.ProductURL,
                    })
                    .ToListAsync();
            }
            catch (Exception ex) {
                _logger.LogError(ex, "Error Occuerred while getting all products");
                throw;
            }
        }

        public async Task<ProductResponseDTO> GetProductByIdAsync(int id)
        {
            try
            {
                return await _context.Products
                    .Include(p => p.Category)
                    .Where(p => p.ProductId == id)
                    .Select(p => new ProductResponseDTO
                    {
                        ProductId = p.ProductId,
                        ProductName = p.ProductName,
                        Description = p.Description,
                        CategoryId = p.CategoryId,
                        CategoryName = p.Category.CategoryName,
                        Price = p.Price,
                        AvailableQty = p.AvailableQty,
                        ProductURL = p.ProductURL
                    })
                    .FirstOrDefaultAsync();
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error Occuerred while getting product by id: {ProductId}", id);
                throw;
            }
        }

        public async Task<IEnumerable<ProductResponseDTO>> GetProductsByCategoryAsync(int categoryId)
        {
            try
            {
                return await _context.Products
                    .Include(p => p.Category)
                    .Where(p => p.CategoryId == categoryId)
                    .Select(p => new ProductResponseDTO
                    {
                        ProductId = p.ProductId,
                        ProductName = p.ProductName,
                        Description = p.Description,
                        CategoryId = p.CategoryId,
                        CategoryName = p.Category.CategoryName,
                        Price = p.Price,
                        AvailableQty = p.AvailableQty,
                        ProductURL = p.ProductURL
                    })
                    .ToListAsync();
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error Occuerred while getting products by category id: {CategoryId}", categoryId);
                throw;
            }
        }

        public async Task<IEnumerable<ProductResponseDTO>> SearchProductAsync(string keyWord)
        {
            try
            {
                if(string.IsNullOrWhiteSpace(keyWord))
                {
                    return await GetAllProductsAsync();
                }

                keyWord = keyWord.ToLower();

                return await _context.Products
                    .Include(p => p.Category)
                    .Where(p => p.ProductName.ToLower().Contains(keyWord) ||
                                p.Description != null && p.Description.ToLower().Contains(keyWord) ||
                                p.Category.CategoryName.ToLower().Contains(keyWord))
                    .Select(p => new ProductResponseDTO
                    {
                        ProductId = p.ProductId,
                        ProductName = p.ProductName,
                        Description = p.Description,
                        CategoryId = p.CategoryId,
                        CategoryName = p.Category.CategoryName,
                        Price = p.Price,
                        AvailableQty = p.AvailableQty,
                        ProductURL = p.ProductURL
                    })
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error Occuerred while searching products with keyword: {KeyWord}", keyWord);
                throw;
            }
        }
    }
}
