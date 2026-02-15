using System.ComponentModel.DataAnnotations;

namespace RestfulAPI_WMS.Models.DTOs.Customer
{
    public class CustomerRequestDto
    {
        [Required(ErrorMessage = "Customer id is required")]
        [StringLength(100)]
        public required string CusId { get; set; }

        [Required(ErrorMessage = "Customer name is required")]
        [StringLength(100)]
        public required string CusName { get; set; }

        [Required(ErrorMessage = "Address is required")]
        [StringLength(255)]
        public required string Address { get; set; }

        [Required(ErrorMessage = "Phone is required")]
        [RegularExpression(@"^[0-9]{9,10}$", ErrorMessage = "Invalid phone number format")]
        [StringLength(20)]
        public required string Phone { get; set; }

    }
}
