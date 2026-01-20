namespace HotelSysAPI.src.Models.DTOs
{
    public class RoomDto
    {
        public int Id { get; set; }
        public required string RoomNumber { get; set; }
        public required string Type { get; set; }
        public  required string Status { get; set; }
        public decimal Price { get; set; }
    }
}