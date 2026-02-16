using RestfulAPI_WMS.Models.DTOs.SaleOrderDetail;
using System.ComponentModel.DataAnnotations;

namespace RestfulAPI_WMS.Models.DTOs.SaleOrder
{
    public class SaleOrderRequestDto
    {
        public DateTime? Date { get; set; }

        [Required(ErrorMessage = "Customer id is required")]
        [StringLength(100)]
        public string CusId { get; set; } = null!;

        [Required]
        [MinLength(1, ErrorMessage = "ต้องมีสินค้าอย่างน้อย 1 รายการ")]
        public List<SaleOrderDetailRequestDto> OrderDetails { get; set; } = new();
    }
}
