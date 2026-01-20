using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelSysAPI.src.Models.Entities
{
    [Table("Users")]
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserId { get; set; }

        [Required]
        [MaxLength(50)]
        public required string UserName { get; set; }

        [Required]
        [MaxLength(255)]
        public required string UserPassword { get; set; }

        [Required]
        [MaxLength(20)]
        public required string Role { get; set; }

        public DateTime CreatedAt { get; set; }

        public ICollection<Staff> StaffMembers { get; set; } = [];

        [Required]
        [MaxLength(255)]
        public required string Email { get; set; }
    }
}