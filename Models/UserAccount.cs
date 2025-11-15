using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QNTBus_Web.Models
{
    public class UserAccount
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Họ và tên")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Số điện thoại")]
        [StringLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Mật khẩu")]
        [StringLength(200)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Vai trò")]
        public int RoleId { get; set; }

        [ForeignKey(nameof(RoleId))]
        public Role? Role { get; set; }

        // Property helper để lấy tên role (backward compatibility)
        [NotMapped]
        public string RoleName => Role?.Name ?? "";
    }
}
