using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QNTBus_Web.Models
{
    public class BusSeat
    {
        public int Id { get; set; }

        [Required]
        public int BusId { get; set; }

        [ForeignKey(nameof(BusId))]
        public Bus? Bus { get; set; }

        [Required]
        [Display(Name = "Mã ghế")]
        public string SeatCode { get; set; } = string.Empty;   // A1, B2,...

        [Display(Name = "Tầng")]
        public string? Deck { get; set; } = "Duoi";

        [Display(Name = "Thứ tự")]
        public int OrderNo { get; set; }

        // 4 trạng thái: Available, Locked, Sold, Selecting
        [Display(Name = "Trạng thái")]
        public string Status { get; set; } = "Available";

        public bool IsActive { get; set; } = true;
    }
}

