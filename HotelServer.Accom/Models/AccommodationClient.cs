namespace HotelServer.Accom.Models
{
    public class AccommodationClient
    {
        public int Id { get; set; }

        public int AccommodationId { get; set; }
        public Accommodations Accommodation { get; set; }

        public int ClientId { get; set; } // Идентификатор клиента из ClientService

        public bool IsMainGuest { get; set; } // Указывает, был ли клиент тем, кто бронировал
        public DateTime AddedAt { get; set; }
    }
}
