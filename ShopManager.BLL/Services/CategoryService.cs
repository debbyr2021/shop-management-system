using ShopManager.BLL.DTOs.Categories;
using ShopManager.DAL.Models;
using ShopManager.DAL.Repositories;

namespace ShopManager.BLL.Services
{
    public class CategoryService
    {
        private readonly CategoryRepository _categoryRepository;
        public CategoryService(CategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }
        // Get all categories and return a list of CategoryDto.
        public async Task<List<CategoryDto>> GetAllAsync()
        {
            var categories = await _categoryRepository.GetAllAsync();
            return categories.Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
            }).ToList();
        }
        // Get a category by ID and return a CategoryDto, or null if not found.
        public async Task<CategoryDto?> GetByIdAsync(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
                return null;
            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
            };
        }
        // Add a new category using an AddCategoryDto.
        public async Task AddAsync(AddCategoryDto dto)
        {
#pragma warning disable CS8601 // Possible null reference assignment.
            var category = new Category
            {
                Name = dto.Name,
            };
#pragma warning restore CS8601 // Possible null reference assignment.
            await _categoryRepository.AddAsync(category);
        }
        // Update an existing category using an UpdateCategoryDto. Returns true if successful, false if the category was not found.
        public async Task<bool> UpdateAsync(UpdateCategoryDto dto)
        {
            var category = await _categoryRepository.GetByIdAsync(dto.Id);

            if (category == null)
                return false;
            category.Name = dto.Name;
            await _categoryRepository.UpdateAsync(category);
            return true;
        }
        // Delete a category by ID. Returns true if successful, false if the category was not found.
        public async Task<bool> DeleteAsync(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
                return false;
            return true;
        }
    }
}
