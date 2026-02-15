using System.ComponentModel.DataAnnotations;

namespace RestfulAPI_WMS.Models.DTOs.StockTransaction
{
    public class StockTransactionResponseDto
    {
        public int TransactionId { get; set; }
        public required string ProductId { get; set; }
        public required string ProductName { get; set; }
        public int InventoryQty { get; set; }
        public required string TransactionType { get; set; }
        public required string RefOrder { get; set; }
        public int BalanceAfter { get; set; }
        public DateTime TransactionDate { get; set; }
    }
}
