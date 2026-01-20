using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelSysAPI.src.Models.Entities
{
    [Table("Rooms")]
    public class Room
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RoomId { get; set; }

        [Required]
        [MaxLength(50)]
        public required string RoomType { get; set; }

        [Required]
        [MaxLength(20)]
        public required string RoomNumber { get; set; }

        [Required]
        [MaxLength(20)]
        public required string Status { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Rate { get; set; }

        public DateTime CreatedAt { get; set; }

        public ICollection<Reservation> Reservations { get; set; } = [];
    }
}