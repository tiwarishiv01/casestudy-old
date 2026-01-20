namespace HotelSysAPI.src.Models.DTOs
{
    public class StaffDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public required string Name { get; set; }
        public required string Designation { get; set; }
        public required string Email { get; set; }
        public required string Address { get; set; }
    }
}