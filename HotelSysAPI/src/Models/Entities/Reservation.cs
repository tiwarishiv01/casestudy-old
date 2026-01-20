using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelSysAPI.src.Models.Entities
{
    [Table("Reservations")]
    public class Reservation
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ReservationId { get; set; }

        [ForeignKey("Guest")]
        public int GuestId { get; set; }

        [ForeignKey("Room")]
        public int RoomId { get; set; }

        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        public int Adults { get; set; }
        public int Children { get; set; }
        public int Nights { get; set; }

        [MaxLength(20)]
        public required string ReservationStatus { get; set; }

        public DateTime CreatedAt { get; set; }

        public required Guest Guest { get; set; }
        public required Room Room { get; set; }
        public ICollection<Payment> Payments { get; set; } = [];
        public ICollection<Bill> Bills { get; set; } = [];
    }
}