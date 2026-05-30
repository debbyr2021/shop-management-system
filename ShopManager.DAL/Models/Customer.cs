using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopManager.DAL.Models
{
    [Index(nameof(Name))]
    public class Customer
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }
        [StringLength(30, MinimumLength = 3)]
        [Required]
        public string Name { get; set; }
        public Address Address { get; set; }
        [StringLength(10, MinimumLength = 10)]
        [Required]
        public string Phone { get; set; }
        public virtual List<Order> Orders { get; set; }
    }
}
