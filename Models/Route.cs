using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QNTBus_Web.Models
{
    public class Route
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Điểm đi")]
        [StringLength(100)]
        public string FromLocation { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Điểm đến")]
        [StringLength(100)]
        public string ToLocation { get; set; } = string.Empty;

        // Property để hiển thị trong dropdown
        [NotMapped]
        public string DisplayName => $"{FromLocation} → {ToLocation}";
    }
}

