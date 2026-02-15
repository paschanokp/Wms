using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestfulAPI_WMS.Models
{
    [Table("stock_transactions")]
    public class StockTransactions 
    {
        [Key]
        [Column("transaction_id")]
        public int TransactionId { get; set; }

        [Column("product_id")]
        [StringLength(100)]
        public required string ProductId { get; set; }

        [ForeignKey("ProductId")]
        public virtual Products? Product { get; set; }

        [Column("inventory_qty")]
        public int InventoryQty { get; set; }

        [Column("transaction_type")]
        public int TransactionType { get; set; }

        [Column("ref_order")]
        [StringLength(100)]
        public required string RefOrder { get; set; }

        [Column("balance_after")]
        public int BalanceAfter { get; set; }

        [Column("transaction_date")]
        public DateTime TransactionDate { get; set; } = DateTime.Now;

    }
}
