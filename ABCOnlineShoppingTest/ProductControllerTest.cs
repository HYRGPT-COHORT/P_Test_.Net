using ABCOnlineShopping.DBContext;
using ABCOnlineShopping.Controllers;
using ABCOnlineShopping.DTOs.ProductDTO;
using ABCOnlineShopping.Repositories.IRepository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using ABCOnlineShopping.Exceptions;

namespace ABCTest
{
    public class ProductControllerTest
    {
        private readonly Mock<IProductRepository> _productRepositoryMock;
        private readonly ProductController _productController;
        private readonly Mock<ILogger<ProductController>> _logger;

        public ProductControllerTest()
        {
            _productRepositoryMock = new Mock<IProductRepository>();
            _logger = new Mock<ILogger<ProductController>>();

            _productController = new ProductController(_productRepositoryMock.Object, _logger.Object);

        }
        [Fact]

        public async Task GetAll_ShouldReturnsOkResult_WithListOfProducts()
        {
            // Arrange
            var products = new List<ProductResponseDTO>
            {
                new ProductResponseDTO { ProductId = 1, ProductName = "Laptop Dell Inspiron", Price = 55000.0m, AvailableQty = 10 },
                new ProductResponseDTO { ProductId = 2, ProductName = "iPhone 15 Pro", Price = 134900.00m, AvailableQty = 5 }
            };
            _productRepositoryMock.Setup(service => service.GetAllProductsAsync()).ReturnsAsync(products);
            // Act
            var result = await _productController.GetAllProducts();
            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnProducts = Assert.IsType<List<ProductResponseDTO>>(okResult.Value);
            Assert.Equal(2, returnProducts.Count);
        }

        [Fact]
        public async Task GetAll_ShouldReturnOkResult_WithEmptyList_WhenNoProductsExist()
        {
            // Arrange
            _productRepositoryMock.Setup(service => service.GetAllProductsAsync()).ReturnsAsync(new List<ProductResponseDTO>());
            // Act
            var result = await _productController.GetAllProducts();
            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnProducts = Assert.IsType<List<ProductResponseDTO>>(okResult.Value);
            Assert.Empty(returnProducts);
        }
        [Fact]
        public async Task GetById_ShouldReturnOkResult_WithProduct_WhenProductExists()
        {
            // Arrange
            int productId = 1;
            var product = new ProductResponseDTO { ProductId = 1, ProductName = "Laptop Dell Inspiron", Price = 55000.00m, AvailableQty = 10 };
            _productRepositoryMock.Setup(service => service.GetProductByIdAsync(productId)).ReturnsAsync(product);
            // Act
            var result = await _productController.GetProductById(productId);
            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnProduct = Assert.IsType<ProductResponseDTO>(okResult.Value);
            Assert.Equal(productId, returnProduct.ProductId);
        }
        [Fact]
        public async Task GetById_ShouldThrowNotFound_WhenProductDoesNotExist()
        {   // Arrange
            int productId = 999;
            _productRepositoryMock.Setup(service => service.GetProductByIdAsync(productId)).ReturnsAsync((ProductResponseDTO)null);
            // Act
            var exception = await Assert.ThrowsAsync<NotFoundException>(async () => await _productController.GetProductById(productId));
            // Assert
            Assert.Equal($"Product with ID {productId} not found", exception.Message);
        }

        //[Fact]
        //public void Test1()
        //{



        //}
    }
}