using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopManager.DAL.Models
{
    [Table("SaleRecords")]
    [Index(nameof(OrderId), nameof(ProductId))]
    public class SaleItems
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("OrderId")]
        public int OrderId { get; set; }
        public virtual Order? Order { get; set; }

        [ForeignKey("ProductId")]
        public int ProductId { get; set; }
        public virtual Product? Product { get; set; }
        [Required]
        [Column("ProductItemsCount")]
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice => Quantity * UnitPrice;
        [NotMapped]
        public string? ProductNameSnapshot { get; set; }
    }
}
