using ShopManager.BLL.DTOs.Customers;
using ShopManager.DAL.Models;
using ShopManager.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopManager.BLL.Services
{
    public class CustomerService
    {
        private readonly CustomerRepository _customerRepository;
        // Constructor that takes a CustomerRepository and assigns it to a private field.
        public CustomerService(CustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }
        // Get all customers and return a list of CustomerDto.
        public async Task<List<CustomerDto>> GetAllAsync()
        {
            var customers = await _customerRepository.GetAllAsync();
            return customers.Select(c => new CustomerDto
            {
                Id = c.Id,
                Name = c.Name,
                Address = new AddressDto
                {
                    Street = c.Address.Street,
                    City = c.Address.City,
                    State = c.Address.State,
                    ZipCode = c.Address.ZipCode,
                    HouseNumber = c.Address.HouseNumber
                },
                Phone = c.Phone
            }).ToList();
        }
        // Get a customer by ID and return a CustomerDto, or null if not found.
        public async Task<CustomerDto?> GetByIdAsync(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null)
                return null;
            return new CustomerDto
            {
                Id = customer.Id,
                Name = customer.Name,
                Address = new AddressDto
                {
                    Street = customer.Address.Street,
                    City = customer.Address.City,
                    State = customer.Address.State,
                    ZipCode = customer.Address.ZipCode,
                    HouseNumber = customer.Address.HouseNumber
                },
                Phone = customer.Phone
            };
        }
        // Add a new customer using an AddCustomerDto.
        public async Task AddAsync(AddCustomerDto dto)
        {
            var customer = new Customer
            {
                Name = dto.Name,
                Phone = dto.Phone,
                Address = new Address
                {
                    Street = dto.Address.Street,
                    City = dto.Address.City,
                    State = dto.Address.State,
                    ZipCode = dto.Address.ZipCode,
                    HouseNumber = dto.Address.HouseNumber
                }
            };
            await _customerRepository.AddAsync(customer);
        }
        // Update an existing customer using an UpdateCustomerDto. Returns true if successful, false if the customer was not found.
        public async Task<bool> UpdateAsync(UpdateCustomerDto dto)
        {
            var customer = await _customerRepository.GetByIdAsync(dto.Id);
            if (customer == null)
                return false;
            customer.Name = dto.Name;
            customer.Address = new Address
            {
                Street = dto.Address.Street,
                City = dto.Address.City,
                State = dto.Address.State,
                ZipCode = dto.Address.ZipCode,
                HouseNumber = dto.Address.HouseNumber
            };
            customer.Phone = dto.Phone;
            await _customerRepository.UpdateAsync(customer);
            return true;
        }
        // Delete a customer by ID.
        public async Task<bool> DeleteAsync(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null) 
                return false;
            await _customerRepository.DeleteAsync(id);
            return true;
        }
    }
}
