using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopManager.BLL.DTOs.Orders
{
    public class AddOrderItemDto
    {
        public int ProductId { get; set; }
        public int Quantity {  get; set; }
    }
}
