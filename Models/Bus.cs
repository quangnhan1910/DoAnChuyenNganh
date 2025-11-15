using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace QNTBus_Web.Models
{
    public class Bus
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Biển số xe")]
        [StringLength(20)]
        public string PlateNumber { get; set; } = string.Empty;

        [Display(Name = "Loại xe")]
        [StringLength(50)]
        public string? BusType { get; set; }    // ghế, giường nằm, limousine...

        [Display(Name = "Số ghế")]
        [Range(1, 100)]
        public int SeatCount { get; set; }

        [Display(Name = "Trạng thái")]
        [StringLength(20)]
        public string? Status { get; set; }     // Hoạt động, Bảo trì, Ngưng

        [Display(Name = "Hình ảnh xe")]
        [StringLength(500)]
        public string? ImagePath { get; set; }  // Hình ảnh đầu tiên (để tương thích ngược)

        [Display(Name = "Danh sách hình ảnh")]
        [StringLength(2000)]
        public string? ImagePaths { get; set; }  // Lưu nhiều hình ảnh dạng JSON array hoặc comma-separated

        // Helper property để lấy danh sách hình ảnh
        [NotMapped]
        public List<string> ImageList
        {
            get
            {
                if (string.IsNullOrEmpty(ImagePaths))
                {
                    // Nếu không có ImagePaths, trả về ImagePath cũ (nếu có)
                    return !string.IsNullOrEmpty(ImagePath) ? new List<string> { ImagePath } : new List<string>();
                }
                // Parse từ JSON hoặc comma-separated
                try
                {
                    return System.Text.Json.JsonSerializer.Deserialize<List<string>>(ImagePaths) ?? new List<string>();
                }
                catch
                {
                    // Nếu không phải JSON, thử split bằng comma
                    return ImagePaths.Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(s => s.Trim())
                        .Where(s => !string.IsNullOrEmpty(s))
                        .ToList();
                }
            }
            set
            {
                if (value == null || !value.Any())
                {
                    ImagePaths = null;
                    ImagePath = null;
                }
                else
                {
                    ImagePaths = System.Text.Json.JsonSerializer.Serialize(value);
                    ImagePath = value.First(); // Giữ hình đầu tiên cho tương thích
                }
            }
        }

        [Display(Name = "Tiện ích")]
        [StringLength(500)]
        public string? Amenities { get; set; }  // Lưu dạng JSON hoặc comma-separated: "Rèm cửa,Dây đai an toàn,Điều hòa"

        // Helper properties để dễ sử dụng
        [NotMapped]
        public bool HasRemCua => Amenities?.Contains("Rèm cửa") ?? false;

        [NotMapped]
        public bool HasDayDaiAnToan => Amenities?.Contains("Dây đai an toàn") ?? false;

        [NotMapped]
        public bool HasGuiKemXeMay => Amenities?.Contains("Gửi kèm xe máy") ?? false;

        [NotMapped]
        public bool HasXeTrungChuyen => Amenities?.Contains("Xe trung chuyển") ?? false;

        [NotMapped]
        public bool HasChanDap => Amenities?.Contains("Chăn đắp") ?? false;

        [NotMapped]
        public bool HasNuocUong => Amenities?.Contains("Nước uống") ?? false;

        [NotMapped]
        public bool HasDieuHoa => Amenities?.Contains("Điều hòa") ?? false;
    }
}

