using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QNTBus_Web.Models
{
    public class Booking
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Chuyến xe")]
        public int TripId { get; set; }

        [ForeignKey(nameof(TripId))]
        public Trip? Trip { get; set; }

        [Required]
        [Display(Name = "Khách hàng")]
        public int UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public UserAccount? User { get; set; }

        [Display(Name = "Số lượng vé")]
        public int TicketCount { get; set; }

        [Display(Name = "Giá mỗi vé")]
        [DataType(DataType.Currency)]
        public decimal PricePerTicket { get; set; }

        [Display(Name = "Tổng tiền")]
        [DataType(DataType.Currency)]
        public decimal TotalAmount { get; set; }

        [Display(Name = "Trạng thái")]
        [StringLength(20)]
        public string Status { get; set; } = "Pending";  // Pending, Confirmed, Cancelled, Completed

        [Display(Name = "Phương thức thanh toán")]
        [StringLength(20)]
        public string PaymentMethod { get; set; } = "Counter";  // Counter (tại quầy), Online (MoMo)

        [Display(Name = "Trạng thái thanh toán")]
        [StringLength(20)]
        public string PaymentStatus { get; set; } = "Pending";  // Pending (chưa thanh toán), Paid (đã thanh toán), Cancelled

        [Display(Name = "Ngày đặt")]
        public DateTime BookingDate { get; set; } = DateTime.Now;

        [Display(Name = "Ghi chú")]
        [StringLength(500)]
        public string? Notes { get; set; }

        // Navigation property cho danh sách ghế đã đặt
        public ICollection<BookingSeat> BookingSeats { get; set; } = new List<BookingSeat>();
    }
}

