using System.ComponentModel.DataAnnotations;

namespace RestfulAPI_WMS.Models.DTOs.SaleOrderDetail
{
    public class SaleOrderDetailRequestDto
    {
        [Required]
        public string ProductId { get; set; } = null!;

        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }
    }
}
