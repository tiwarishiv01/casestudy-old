namespace HotelSysAPI.src.Models.DTOs
{
    public class InventoryDto
    {
        public int Id { get; set; }
        public required string ItemName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}