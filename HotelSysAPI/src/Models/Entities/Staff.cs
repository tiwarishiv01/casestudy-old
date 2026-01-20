using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelSysAPI.src.Models.Entities
{
    [Table("Staff")]
    public class Staff
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int StaffId { get; set; }

        [Required]
        [MaxLength(100)]
        public required string EmpName { get; set; }

        public int Age { get; set; }

        [MaxLength(200)]
        public required string EmpAddr { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Salary { get; set; }

        [MaxLength(50)]
        public required string Designation { get; set; }

        [MaxLength(100)]
        public required string Email { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }

        public DateTime CreatedAt { get; set; }

        public required User User { get; set; }
    }
}