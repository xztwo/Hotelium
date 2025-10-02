namespace HotelServer.Accom.Models
{
    public class AccommodationServiceRecord
    {
        public int Id { get; set; }

        public int AccommodationId { get; set; }
        public Accommodations Accommodation { get; set; }

        public int ServiceId { get; set; }
        public ServiceCatalog Service { get; set; }

        public int Quantity { get; set; }
        public DateTime Timestamp { get; set; }

        public decimal TotalPrice { get; set; }
        public bool IsPaid { get; set; }
        public DateTime? PaymentDate { get; set; }
        public string PaymentMethod { get; set; } // "cash", "card", "room_charge"
        public string Notes { get; set; } // Дополнительные заметки
    }
}
