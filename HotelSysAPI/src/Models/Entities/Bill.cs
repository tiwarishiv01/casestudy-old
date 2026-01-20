using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelSysAPI.src.Models.Entities
{
    [Table("Bills")]
    public class Bill
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int BillId { get; set; }

        [ForeignKey("Reservation")]
        public int ReservationId { get; set; }

        [MaxLength(50)]
        public required string BillingNo { get; set; }

        [MaxLength(100)]
        public required string StayDates { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Taxes { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Services { get; set; }

        public DateTime CreatedAt { get; set; }

        public required Reservation Reservation { get; set; }
    }
}