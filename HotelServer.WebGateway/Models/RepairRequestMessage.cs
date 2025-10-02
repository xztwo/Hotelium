namespace HotelServer.WebGateway.Models
{
    public class RepairRequestMessage
    {
        public int Id { get; set; }
        public string RoomNumber { get; set; } = null!;
        public string Description { get; set; } = null!;
        public bool Completed { get; set; }
        public string Status { get; set; } = "Ожидает";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}