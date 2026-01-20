using System.ComponentModel.DataAnnotations;

namespace HotelSysAPI.src.Models.DTOs
{
    public class ChatMessageDto
    {
        [Required]
        public string Message { get; set; } = string.Empty;
        public string? UserId { get; set; }
    }

    public class ChatResponseDto
    {
        public string Response { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string Context { get; set; } = string.Empty;
    }

    public class HotelContextDto
    {
        public int TotalRooms { get; set; }
        public int AvailableRooms { get; set; }
        public int TotalGuests { get; set; }
        public int ActiveReservations { get; set; }
        public int TotalStaff { get; set; }
        public decimal TotalRevenue { get; set; }
        public List<string> RoomTypes { get; set; } = new List<string>();
        public List<string> AvailableServices { get; set; } = new List<string>();
    }
}
