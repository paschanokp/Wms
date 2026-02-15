namespace RestfulAPI_WMS.Models.DTOs.Product
{
    public class ProductResponseDto
    {
        public required string ProductId { get; set; }
        public required string ProductName { get; set; }
        public required string Unit { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal SalePrice { get; set; }
        public int Inventory { get; set; }
        public int MinStock { get; set; }
        public bool IsActive { get; set; }

        //ไว้ดักว่าสินค้าใกล้หมดรึยัง ไว้ทำแจ้งเตือน
        public required string StockStatus { get; set; }
    }
}
