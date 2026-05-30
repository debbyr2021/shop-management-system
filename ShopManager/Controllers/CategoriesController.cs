using Microsoft.AspNetCore.Mvc;
using ShopManager.BLL.DTOs.Categories;
using ShopManager.BLL.Services;

namespace ShopManager.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController:ControllerBase
    {
        private readonly CategoryService _categoryService;
        public CategoriesController(CategoryService categoryService)
        {
            _categoryService = categoryService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _categoryService.GetAllAsync();
            return Ok(categories);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var category = await _categoryService.GetByIdAsync(id);
            if(category == null) 
                return NotFound();
            return Ok(category);
        }
        [HttpPost]
        public async Task<IActionResult> Add(AddCategoryDto dto)
        {
            await _categoryService.AddAsync(dto);
            return Ok(dto);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(UpdateCategoryDto dto)
        {
            var result = await _categoryService.UpdateAsync(dto);
            if(!result)
                return NotFound();
            return Ok();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _categoryService.DeleteAsync(id);
            return Ok();
        }
    }
}
