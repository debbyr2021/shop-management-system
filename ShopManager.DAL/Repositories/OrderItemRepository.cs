using Microsoft.EntityFrameworkCore;
using ShopManager.DAL.Context;
using ShopManager.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopManager.DAL.Repositories
{
    public class OrderItemRepository
    {
        private readonly ShopDbContext _context;

        public OrderItemRepository(ShopDbContext context)
        {
            _context = context;
        }
        public async Task<List<SaleItems>> GetAllAsync()
        {
            return await _context.OrderItems
                 .Include(oi => oi.Product)
                 .ToListAsync();
        }
        public async Task<List<SaleItems>> GetByOrderIdAsync(int orderId)
        {
            return await _context.OrderItems
                .Where(oi => oi.OrderId == orderId)
                .Include(oi => oi.Product)
                .ToListAsync();
        }
        public async Task<List<SaleItems>> GetByProductIdAsync(int productId)
        {
            return await _context.OrderItems
                .Where(oi => oi.ProductId == productId)
                .Include(oi => oi.Product)
                .ToListAsync();
        }
        public async Task<SaleItems?> GetByIdAsync(int id)
        {
            return await _context.OrderItems
                .Include(oi => oi.Product)
                .FirstOrDefaultAsync(oi => oi.Id == id);
        }
        public async Task AddAsync(SaleItems item)
        {
            await _context.OrderItems.AddAsync(item);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(SaleItems item)
        {
            var existing = await _context.OrderItems.FindAsync(item.Id);

            if (existing != null)
            {
                existing.Quantity = item.Quantity;
                existing.ProductId = item.ProductId;
                existing.UnitPrice = item.UnitPrice;
                existing.ProductNameSnapshot = item.ProductNameSnapshot;

                await _context.SaveChangesAsync();
            }
        }
        public async Task DeleteAsync(int id)
        {
            var item = await _context.OrderItems.FindAsync(id);
            if (item != null)
            {
                _context.OrderItems.Remove(item);
                await _context.SaveChangesAsync();
            }
        }
    }
}
