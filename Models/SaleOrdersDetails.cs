using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestfulAPI_WMS.Models
{
    [Table("sale_orders_details")]
    public class SaleOrderDetails : BaseEntity
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("sale_id")]
        public int SaleId { get; set; }

        [ForeignKey("SaleId")]
        public virtual required SaleOrders SaleOrder { get; set; }

        [Column("product_id")]
        [StringLength(100)] 
        public required string ProductId { get; set; }

        [ForeignKey("ProductId")]
        public virtual Products? Product { get; set; }

        [Column("amount")]
        public int Amount { get; set; } 

        [Column("total", TypeName = "decimal(18,2)")]
        public decimal Total { get; set; }
    }
}
