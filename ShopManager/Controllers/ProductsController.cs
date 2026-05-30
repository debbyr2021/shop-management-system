using Microsoft.AspNetCore.Mvc;
using ShopManager.BLL.DTOs.Products;
using ShopManager.BLL.Services;

namespace ShopManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController:ControllerBase
    {
       private readonly ProductService _productService;
       public ProductsController(ProductService productService)
       {
            _productService = productService;
       }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var product = await _productService.GetAllAsync();
            return Ok(product);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            if(product == null) 
                return NotFound();
            return Ok(product);
        }
        [HttpPost]
        public async Task<IActionResult> Add(AddProductDto dto)
        {
            await _productService.AddAsync(dto);
            return Ok(dto);
        }
        [HttpPut]
        public async Task<IActionResult> Update(UpdateProductDto dto)
        {
            var result = await _productService.UpdateAsync(dto);
            if(!result)
                return NotFound();
            return Ok();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _productService.DeleteAsync(id);
            return Ok();
        }
    }
}
