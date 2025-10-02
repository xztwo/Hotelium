using System.ComponentModel.DataAnnotations;

namespace HotelServer.Booking.Models
{
    public class BookingRecord
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ClientId { get; set; }

        [Required]
        public DateTime CheckInDate { get; set; }

        [Required]
        public DateTime CheckOutDate { get; set; }
        [Required]
        public string Status { get; set; }
        [Required]
        public int NumOfGuests {  get; set; }
        public int RoomId { get; set; }
    }
}