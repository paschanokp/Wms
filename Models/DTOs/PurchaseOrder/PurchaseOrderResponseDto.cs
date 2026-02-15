namespace RestfulAPI_WMS.Models.DTOs.PurchaseOrder
{
    public class PurchaseOrderResponseDto
    {
        public int PurchaseId { get; set; }
        public DateTime Date { get; set; }
        public string ProductId { get; set; } = string.Empty;
        public string? ProductName { get; set; } 
        public decimal PurchasePrice { get; set; }
        public decimal UnitPrice { get; set; }
        public string? Unit { get; set; } 
        public int Quantity { get; set; }
        public decimal Total { get; set; }
        public int Status { get; set; }
        public string StatusName { get; set; } = string.Empty;

    }
}
