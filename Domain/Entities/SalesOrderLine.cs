
using System.ComponentModel.DataAnnotations;
namespace SalesOrderAPI.Domain.Entities
{
    public class SalesOrderLine
    {
        [Key]
        public int LineId { get; set; }
        public int SalesOrderId { get; set; }
        public int ItemId { get; set; }
        public string? Note { get; set; }
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal TaxRate { get; set; }
        public decimal ExclAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal InclAmount { get; set; }

        // Navigation properties
        public Item? Item { get; set; }
    }
}
