using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelSysAPI.src.Models.Entities
{
    [Table("Guests")]
    public class Guest
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int GuestId { get; set; }

        [Required]
        [MaxLength(100)]
        public required string Name { get; set; }

        [Required]
        [MaxLength(100)]
        [EmailAddress]
        public required string Email { get; set; }

        [MaxLength(10)]
        public required string Gender { get; set; }

        [MaxLength(200)]
        public required string Address { get; set; }

        [MaxLength(20)]
        public required string PhNum { get; set; }

        public DateTime CreatedAt { get; set; }

        public ICollection<Reservation> Reservations { get; set; } = [];
    }
}