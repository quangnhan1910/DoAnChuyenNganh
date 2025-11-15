using System.ComponentModel.DataAnnotations;

namespace QNTBus_Web.Models
{
    public class BusStation
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên điểm đón là bắt buộc")]
        [Display(Name = "Tên điểm đón")]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Địa chỉ điểm đón là bắt buộc")]
        [Display(Name = "Địa chỉ điểm đón")]
        [StringLength(500)]
        public string Address { get; set; } = string.Empty;

        [Display(Name = "Tên điểm trả")]
        [StringLength(200)]
        public string? ArrivalName { get; set; }

        [Display(Name = "Địa chỉ điểm trả")]
        [StringLength(500)]
        public string? ArrivalAddress { get; set; }

        [Display(Name = "Trạng thái")]
        [StringLength(20)]
        public string Status { get; set; } = "Hoạt động"; // Hoạt động, Đóng cửa
    }
}

