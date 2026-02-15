namespace RestfulAPI_WMS.Models.DTOs.Customer
{
    public class CustomerResponseDto
    {
        public required string CusId { get; set; }
        public required string CusName { get; set; }
        public required string Address { get; set; }
        public required string Phone { get; set; }
        public bool IsActive { get; set; }
    }
}
