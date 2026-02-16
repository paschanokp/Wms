using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestfulAPI_WMS.Models
{
    [Table("sale_orders")]
    public class SaleOrders : BaseEntity
    {
        [Key]
        [Column("sale_id")]
        public int SaleId { get; set; }

        [Column("date")]
        public DateTime Date { get; set; } = DateTime.Now;

        [Column("total", TypeName = "decimal(18,2)")]
        public decimal Total { get; set; }

        [Column("cus_id")]
        [StringLength(100)] 
        public required string CusId { get; set; }

        [Column("status")]
        public int Status { get; set; } = 0;

        [ForeignKey(nameof(CusId))]
        public virtual Customers? Customer { get; set; }

        public virtual ICollection<SaleOrderDetails> SaleOrderDetails { get; set; } = new List<SaleOrderDetails>();

    }

}