using System.ComponentModel.DataAnnotations;

namespace RestfulAPI_WMS.Models.DTOs.PurchaseOrder
{
    public class PurchaseOrderRequestDto
    {
        public DateTime? Date { get; set; }

        [Required(ErrorMessage = "Product id is required")]
        [StringLength(100)]
        public string ProductId { get; set; } = null!;

        [Required(ErrorMessage = "Quantity is required")]
        [Range(1, 999999, ErrorMessage = "Quantity must be greater than 0")]
        public int? Quantity { get; set; }
    }
}
