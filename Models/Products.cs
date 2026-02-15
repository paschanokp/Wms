using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestfulAPI_WMS.Models
{
    [Table("products")]
    public class Products : BaseEntity
    {
        [Key]
        [Column("product_id")]
        [StringLength(100)]
        public required string ProductId { get; set; }

        [Column("product_name")]
        [Required] 
        [StringLength(100)]
        public required string ProductName { get; set; }

        [Column("unit")]
        [Required] 
        [StringLength(100)]
        public required string Unit { get; set; }

        [Column("purchase_price", TypeName = "decimal(18,2)")]
        public decimal PurchasePrice { get; set; }

        [Column("sale_price", TypeName = "decimal(18,2)")]
        public decimal SalePrice { get; set; }

        [Column("inventory")]
        public int Inventory { get; set; } = 0;

        //กำหนดไว้เพื่อความยืดหยุ่นของการแจ้งเตือนสถานะสินค้าคงคลัง เช่น ต้องการให้มีการแจ้งเตือนเติมของเมื่อสินค้าเหลือเท่าไหร่
        [Column("min_stock")]
        public int MinStock { get; set; } = 5;

        //ใช้ทำ softDelete
        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        public virtual ICollection<SaleOrderDetails> SaleOrderDetails { get; set; } = new List<SaleOrderDetails>();
        public virtual ICollection<PurchaseOrders> PurchaseOrders { get; set; } = new List<PurchaseOrders>();
    }
}