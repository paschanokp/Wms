using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestfulAPI_WMS.Models
{
    [Table("customers")]
    public class Customers : BaseEntity
    {
        [Key]
        [Column("cus_id")]
        [StringLength(100)]
        public required string CusId { get; set; }

        [Column("cus_name")]
        [Required]
        [StringLength(100)]
        public required string CusName { get; set; }

        [Column("address")]
        [Required]
        [StringLength(255)]
        public required string Address { get; set; }

        [Column("phone")]
        [Required]
        [StringLength(20)]
        public required string Phone { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        public virtual required ICollection<SaleOrders> SaleOrders { get; set; }
    }
}
