using System.ComponentModel.DataAnnotations;

namespace QNTBus_Web.Models
{
    public class Role
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Tên vai trò")]
        public string Name { get; set; } = string.Empty;

        [StringLength(200)]
        [Display(Name = "Mô tả")]
        public string? Description { get; set; }

        // Navigation property
        public ICollection<UserAccount>? UserAccounts { get; set; }
    }
}

