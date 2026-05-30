using Microsoft.EntityFrameworkCore;
using ShopManager.BLL.DTOs.Orders;
using ShopManager.DAL.Context;
using ShopManager.DAL.Models;
using ShopManager.DAL.Repositories;

namespace ShopManager.BLL.Services
{
    public class OrderService
    {
        private readonly OrderRepository _orderRepository;
        private readonly ProductRepository _productRepository;
        private readonly CategoryRepository _categoryRepository;

        public OrderService(OrderRepository orderRepository, ProductRepository productRepository, CategoryRepository categoryRepository)
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }

        // ---------------- GET ALL ----------------
        public async Task<List<OrderDto>> GetAllAsync()
        {
            var orders = await _orderRepository.GetAllAsync();
            return orders.Select(MapOrderToDto).ToList();
        }

        // ---------------- GET BY ID ----------------
        public async Task<OrderDto?> GetByIdAsync(int id)
        {
            var order = await _orderRepository.GetByIdAsync(id);

            if (order == null)
                return null;

            return MapOrderToDto(order);
        }

        // ---------------- ADD ORDER ----------------
        public async Task<OrderDto> AddOrderAsync(AddOrderDto dto)
        {
            if (dto.Items == null || !dto.Items.Any())
                throw new Exception("Order must contain items");

            var orderItems = new List<SaleItems>();

            foreach (var item in dto.Items)
            {
                var product = await _productRepository.GetByIdAsync(item.ProductId);

                if (product == null)
                    throw new Exception($"Product {item.ProductId} not found");

                if (item.Quantity <= 0)
                    throw new Exception("Quantity must be greater than 0");

                orderItems.Add(new SaleItems
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price,
                    ProductNameSnapshot = product.Name
                });
            }

#pragma warning disable CS8601 // Possible null reference assignment.
            var order = new Order
            {
                CustomerId = dto.CustomerId,
                Date = DateTime.Now,
                OrderItems = orderItems
            };
#pragma warning restore CS8601 // Possible null reference assignment.

            await _orderRepository.AddAsync(order);

            //the order object should now have its Id populated by the repository after being added
            var fullOrder = await _orderRepository.GetByIdAsync(order.Id);

            return MapOrderToDto(fullOrder!);
        }

        // ---------------- UPDATE ----------------
        public async Task<OrderDto?> UpdateAsync(int orderId,AddOrderDto dto)
        {
            var order = await _orderRepository.GetByIdAsync(orderId);

            if (order == null)
                return null;
            order.CustomerId = dto.CustomerId;

            foreach(var item in dto.Items)
            {
                var existingItem = order.OrderItems
            .FirstOrDefault(x => x.ProductId == item.ProductId);

                if (existingItem == null)
                {
                    throw new Exception("Cannot add/remove products in update. Only quantity update is allowed.");
                }
                existingItem.Quantity = item.Quantity;
            }
            await _orderRepository.SaveChangesAsync();
            var updatedOrder = await _orderRepository.GetByIdAsync(orderId);
            return MapOrderToDto(updatedOrder!);
        }

        // ---------------- DELETE ----------------
        public async Task DeleteAsync(int id)
        {
            await _orderRepository.DeleteAsync(id);
        }

        // ---------------- MAPPER ----------------
        private OrderDto MapOrderToDto(Order order)
        {
            return new OrderDto
            {
                Id = order.Id,
                CustomerName = order.CustomerName,
                OrderDate = order.Date,
                Items = order.OrderItems.Select(oi => new OrderItemDto
                {
                    ProductName = oi.ProductNameSnapshot,
                    Quantity = oi.Quantity,
                    Price = oi.UnitPrice,
                    TotalPrice = oi.Quantity * oi.UnitPrice
                }).ToList()
            };
        }
    }
}