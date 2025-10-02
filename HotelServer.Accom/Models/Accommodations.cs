using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelServer.Accom.Models
{
    public class Accommodations
    {
        [Key]
        public int Id { get; set; }

        public int? BookingId { get; set; } // Может быть null, если проживание без бронирования

        [ForeignKey("BookingId")]

        public int RoomId { get; set; }

        [ForeignKey("RoomId")]

        [Required]
        public DateTime CheckInDate { get; set; }

        public DateTime? PlannedCheckOutDate { get; set; }

        public DateTime? ActualCheckOutDate { get; set; }

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Active"; // Например: Active, CheckedOut, Cancelled

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal BasePrice { get; set; } // Базовая цена за номер ЗА НОЧЬ

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalCost { get; set; } // Общая стоимость (проживание + услуги)

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PaidAmount { get; set; }

        public List<AccommodationClient> Clients { get; set; } = new();

        public List<AccommodationServiceRecord> Services { get; set; } = new();

        // Расчетное свойство - количество ночей
        [NotMapped]
        public int NightsCount
        {
            get
            {
                if (!PlannedCheckOutDate.HasValue) return 0;
                return (PlannedCheckOutDate.Value.Date - CheckInDate.Date).Days;
            }
        }

        // Расчетное свойство - стоимость ТОЛЬКО проживания
        [NotMapped]
        public decimal RoomCost
        {
            get
            {
                return BasePrice * NightsCount;
            }
        }

        // Метод для обновления общей стоимости
        public void UpdateTotalCost()
        {
            // Стоимость проживания (номер * количество ночей)
            decimal roomCost = BasePrice * NightsCount;

            // Стоимость всех услуг
            decimal servicesCost = Services.Sum(s => s.TotalPrice);

            TotalCost = roomCost + servicesCost;
        }
    }
}
