using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QNTBus_Web.Models
{
    public class BookingSeat
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Booking")]
        public int BookingId { get; set; }

        [ForeignKey(nameof(BookingId))]
        public Booking? Booking { get; set; }

        [Required]
        [Display(Name = "Ghế")]
        public int SeatId { get; set; }

        [ForeignKey(nameof(SeatId))]
        public BusSeat? Seat { get; set; }

        [Display(Name = "Mã ghế")]
        [StringLength(10)]
        public string SeatCode { get; set; } = string.Empty;  // Lưu để dễ hiển thị
    }
}

