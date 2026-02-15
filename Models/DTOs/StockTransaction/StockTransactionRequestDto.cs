using System.ComponentModel.DataAnnotations;

namespace RestfulAPI_WMS.Models.DTOs.StockTransaction
{
    public class StockTransactionRequestDto
    {
        [Required]
        public required string ProductId { get; set; }

        [Required]
        public int InventoryQty { get; set; }
    }
}
