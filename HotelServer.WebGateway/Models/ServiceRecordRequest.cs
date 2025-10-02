namespace HotelServer.WebGateway.Models
{
    public class ServiceRecordRequest
    {
        public int AccommodationId { get; set; }
        public int ServiceId { get; set; }
        public int Quantity { get; set; }
        public bool PayNow { get; set; }
        public string PaymentMethod { get; set; } = "cash";
    }
}
