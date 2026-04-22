using System.ComponentModel.DataAnnotations;
namespace SalesOrderAPI.Domain.Entities
{
    public class SalesOrder
    {
        [Key]
        public int SalesOrderId { get; set; }
        public int ClientId { get; set; }
        public string? InvoiceNo { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public string? ReferenceNo { get; set; }
        public decimal TotalExcl { get; set; }
        public decimal TotalTax { get; set; }
        public decimal TotalIncl { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public Client? Client { get; set; }
        public List<SalesOrderLine> Lines { get; set; } = new();
    }
}
