using System;
using System.ComponentModel.DataAnnotations;

namespace QNTBus_Web.ViewModels
{
    public class BookingViewModel
    {
        // lấy từ user
        [Display(Name = "Họ và tên")]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Số điện thoại")]
        public string PhoneNumber { get; set; } = string.Empty;

        // nhập thêm khi đặt vé
        [Required]
        [Display(Name = "Tuyến / chuyến")]
        public string Route { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Ngày đi")]
        [DataType(DataType.Date)]
        public DateTime TravelDate { get; set; } = DateTime.Today;

        [Display(Name = "Ghi chú")]
        public string? Note { get; set; }
    }
}
