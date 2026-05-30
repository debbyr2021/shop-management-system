using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopManager.BLL.DTOs.Orders
{
    public class AddOrderDto
    {
        public int CustomerId { get; set; }
        public string? CustomerName {  get; set; }
        public List<AddOrderItemDto>? Items { get; set; }
    }
}
