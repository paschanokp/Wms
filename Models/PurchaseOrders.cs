using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestfulAPI_WMS.Models
{
    [Table("purchase_orders")]
    public class PurchaseOrders : BaseEntity
    {
        [Key]
        [Column("purchase_id")]
        public int PurchaseId { get; set; }

        [Column("date")]
        public DateTime Date { get; set; } = DateTime.Now;

        [Column("product_id")]
        [StringLength(100)] 
        public string ProductId { get; set; } = null!;

        [ForeignKey("ProductId")]
        public virtual Products? Product { get; set; }

        [Column("unit_price",TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [Column("quantity")]
        public int Quantity { get; set; }

        [Column("total", TypeName = "decimal(18,2)")]
        public decimal Total { get; set; }

        [Column("status")] 
        public int Status { get; set; } = 0;
    }
}