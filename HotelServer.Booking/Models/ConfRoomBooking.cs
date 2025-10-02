using System.ComponentModel.DataAnnotations;

namespace HotelServer.Booking.Models
{
    public class ConferenceRoomBooking
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ClientId { get; set; }

        [Required]
        public DateTime StartTime { get; set; } // Используем DateTime вместо строки

        [Required]
        public DateTime EndTime { get; set; }

        [Required]
        public int GuestsCount { get; set; }

        public string? Notes { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        public string Status { get; set; } = "Active"; // Active, Cancelled, Completed
    }
}