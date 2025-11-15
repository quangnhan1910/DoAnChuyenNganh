using System.ComponentModel.DataAnnotations;

namespace QNTBus_Web.Models
{
    public class Driver
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Họ và tên")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Số điện thoại")]
        [StringLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Display(Name = "Địa chỉ")]
        [StringLength(200)]
        public string? Address { get; set; }

        [Display(Name = "Trạng thái")]
        [StringLength(20)]
        public string? Status { get; set; } = "Hoạt động"; // Hoạt động, Nghỉ phép, Nghỉ việc

        [Display(Name = "Ghi chú")]
        [StringLength(500)]
        public string? Notes { get; set; }
    }
}

