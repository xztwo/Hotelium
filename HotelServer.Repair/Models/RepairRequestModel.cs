namespace HotelServer.Repair.Models
{
    public class RepairRequestModel
    {
        public int Id { get; set; }
        public required string RoomNumber { get; set; }
        public required string Description { get; set; }
        public bool Completed { get; set; }
        public string Status { get; set; } = "Ожидает";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}