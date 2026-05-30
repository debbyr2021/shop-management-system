using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopManager.BLL.DTOs.Customers
{
    public class UpdateCustomerDto
    {
        public int Id { get; set; }
        public string Name { get; set; } 
        public AddressDto Address { get; set; } 
        public string Phone { get; set; }
    }
}
