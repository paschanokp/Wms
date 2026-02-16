using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestfulAPI_WMS.Models.DTOs.SaleOrderDetail
{
    public class SaleOrderDetailResponseDto
    {    
        public int Id { get; set; }
        public int SaleId { get; set; }
        public string ProductId { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
        public int Quantity { get; set; }
          
        public decimal Total { get; set; }  

    }
}
