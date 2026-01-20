namespace HotelSysAPI.src.Models.DTOs
{
    public class ReservationDto
    {
        public int Id { get; set; }
        public int GuestId { get; set; }
        public int RoomId { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public required string Status { get; set; }
        public string? PaymentStatus { get; set; } // NEW: Payment status for UI
    }
}