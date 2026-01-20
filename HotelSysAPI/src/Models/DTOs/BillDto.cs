namespace HotelSysAPI.src.Models.DTOs
{
    public class BillDto
    {
        public int Id { get; set; }
        public int ReservationId { get; set; }
        public decimal Amount { get; set; }
        public DateTime IssueDate { get; set; }
    }
}