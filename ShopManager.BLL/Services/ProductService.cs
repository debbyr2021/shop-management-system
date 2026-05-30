using ShopManager.BLL.DTOs.Products;
using ShopManager.DAL.Models;

namespace ShopManager.BLL.Services
{
    public class ProductService
    {
        private readonly ProductRepository? _productRepository;
        public ProductService(ProductRepository? productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<List<ProductDto>> GetAllAsync()
        {
#pragma warning disable CS8602 // Dereference of a possibly null reference.
            var products = await _productRepository.GetAllAsync();
#pragma warning restore CS8602 // Dereference of a possibly null reference.
            return products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = (double)p.Price,
                CategoryName = p.Category?.Name
            }).ToList();
        }
        public async Task<ProductDto?> GetByIdAsync(int id)
        {
#pragma warning disable CS8602 // Dereference of a possibly null reference.
            var product = await _productRepository.GetByIdAsync(id);
#pragma warning restore CS8602 // Dereference of a possibly null reference.
            if (product == null)
                return null;
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = (double)product.Price,
                CategoryName = product.Category?.Name
            };
        }
        public async Task AddAsync(AddProductDto dto)
        {
#pragma warning disable CS8601 // Possible null reference assignment.
            var product = new Product
            {
                Name = dto.Name,
                Price = (decimal)dto.Price,
                CategoryId = dto.CategoryId,
            };
#pragma warning restore CS8601 // Possible null reference assignment.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
            await _productRepository.AddAsync(product);
#pragma warning restore CS8602 // Dereference of a possibly null reference.
        }
        public async Task<bool> UpdateAsync(UpdateProductDto dto)
        {
#pragma warning disable CS8602 // Dereference of a possibly null reference.
            var product = await _productRepository.GetByIdAsync(dto.Id);
#pragma warning restore CS8602 // Dereference of a possibly null reference.
            if (product == null)
                return false;
#pragma warning disable CS8601 // Possible null reference assignment.
            product.Name = dto.Name;
#pragma warning restore CS8601 // Possible null reference assignment.
            product.Price = (decimal)dto.Price;
            product.CategoryId = dto.CategoryId;
            await _productRepository.UpdateAsync(product);
            return true;
        }
        public async Task DeleteAsync(int id)
        {
#pragma warning disable CS8602 // Dereference of a possibly null reference.
            await _productRepository.DeleteAsync(id);
#pragma warning restore CS8602 // Dereference of a possibly null reference.
        }
    }
}
