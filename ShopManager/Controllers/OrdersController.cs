using Microsoft.AspNetCore.Mvc;
using ShopManager.BLL.DTOs.Orders;
using ShopManager.BLL.Services;

namespace ShopManager.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly OrderService _orderService;
        public OrdersController(OrderService orderService) 
        { 
            _orderService = orderService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var orders = await _orderService.GetAllAsync();
            return Ok(orders);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var order = await _orderService.GetByIdAsync(id);
            if (order == null)
                return NotFound();
            return Ok(order);
        }
        [HttpPost]
        public async Task<IActionResult> Add(AddOrderDto dto)
        {
            var result = await _orderService.AddOrderAsync(dto);
            return Ok(result);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, AddOrderDto dto)
        {
            var updated = await _orderService.UpdateAsync(id, dto);
            if(updated == null) 
                return NotFound();
            return Ok(updated);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _orderService.DeleteAsync(id);
            return NoContent();
        }
    }
}
