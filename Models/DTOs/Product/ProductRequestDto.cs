using System.ComponentModel.DataAnnotations;

namespace RestfulAPI_WMS.Models.DTOs.Product
{
    public class ProductRequestDto
    {
        [Required(ErrorMessage = "Product id is required")]
        [StringLength(100)]
        public required string ProductId { get; set; }

        [Required(ErrorMessage = "Product name is required")]
        [StringLength(100)]
        public required string ProductName { get; set; }

        [Required(ErrorMessage = "Unit is required")]
        [StringLength(100)]
        public required string Unit { get; set; }

        [Required(ErrorMessage = "Purchase Price is required")]
        [Range(0, 9999999999.99, ErrorMessage = "Error")]
        public decimal? PurchasePrice { get; set; }

        [Required(ErrorMessage = "Sale Price is required")]
        [Range(0, 9999999999.99, ErrorMessage = "Error")]
        public decimal? SalePrice { get; set; }

        [Required(ErrorMessage = "MinStock is required")]
        [Range(0, 9999999, ErrorMessage = "MinStock must be 0 or more")]
        public int? MinStock { get; set; }

    }
}
