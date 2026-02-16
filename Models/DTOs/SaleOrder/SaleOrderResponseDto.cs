using RestfulAPI_WMS.Models.DTOs.SaleOrderDetail;
using System.ComponentModel.DataAnnotations;

namespace RestfulAPI_WMS.Models.DTOs.SaleOrder
{
    public class SaleOrderResponseDto
    {
        public int SaleId { get; set; }
        public DateTime Date { get; set; }
        public decimal Total { get; set; }
        public string CusId { get; set; } = string.Empty;
        public string? CusName { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public bool IsActive { get; set; }
        public string StatusName { get; set; } = string.Empty;
        public List<SaleOrderDetailResponseDto> OrderDetails { get; set; } = new();
    }
}
