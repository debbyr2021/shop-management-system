using Microsoft.AspNetCore.Mvc;
using ShopManager.BLL.Services;
using ShopManager.BLL.DTOs.Customers;

namespace ShopManager.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController: ControllerBase
    {
        private readonly CustomerService _customerService;
        public CustomerController(CustomerService customerService)
        {
            _customerService = customerService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var customers = await _customerService.GetAllAsync();
            return Ok(customers);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await _customerService.GetByIdAsync(id);
            if(customer == null) 
                return NotFound();
            return Ok(customer);
        }
         [HttpPost]
        public async Task<IActionResult> Add(AddCustomerDto dto)
        {
            await _customerService.AddAsync(dto);
            return Ok();
        }
        [HttpPut]
        public async Task<IActionResult> Update(UpdateCustomerDto dto)
        {
            var result = await _customerService.UpdateAsync(dto);
            if(!result)
                return NotFound();
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _customerService.DeleteAsync(id);
            if (!result)
                return NotFound();
            return NoContent();
        }
    }
}
