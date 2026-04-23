using ABCOnlineShopping.DTOs.ProductDTO;

namespace ABCOnlineShopping.Repositories.IRepository
{
    public interface IProductRepository
    {
        Task<IEnumerable<ProductResponseDTO>> GetAllProductsAsync();
        Task<ProductResponseDTO> GetProductByIdAsync(int id);
        Task<IEnumerable<ProductResponseDTO>> SearchProductAsync(string keyWord);
        Task<IEnumerable<ProductResponseDTO>> GetProductsByCategoryAsync(int categoryId);
    }
}
