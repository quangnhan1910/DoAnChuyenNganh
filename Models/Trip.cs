using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QNTBus_Web.Models
{
    public class Trip
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Tuyến xe")]
        public int RouteId { get; set; }

        [ForeignKey(nameof(RouteId))]
        public Route? Route { get; set; }

        [Required]
        [Display(Name = "Xe chạy")]
        public int BusId { get; set; }

        [ForeignKey(nameof(BusId))]
        public Bus? Bus { get; set; }

        [Required]
        [Display(Name = "Giờ khởi hành")]
        [DataType(DataType.DateTime)]
        public DateTime DepartureTime { get; set; }

        [Display(Name = "Giờ đến dự kiến")]
        [DataType(DataType.DateTime)]
        public DateTime? ArrivalTime { get; set; }

        // Helper properties để tách date và time trong View
        [NotMapped]
        [Display(Name = "Ngày đi")]
        public DateTime DepartureDate
        {
            get => DepartureTime.Date;
            set => DepartureTime = value.Date.Add(DepartureTime.TimeOfDay);
        }

        [NotMapped]
        [Display(Name = "Giờ khởi hành")]
        public TimeSpan DepartureTimeOnly
        {
            get => DepartureTime.TimeOfDay;
            set => DepartureTime = DepartureTime.Date.Add(value);
        }

        [NotMapped]
        [Display(Name = "Ngày đến")]
        public DateTime? ArrivalDate
        {
            get => ArrivalTime?.Date;
            set
            {
                if (value.HasValue)
                {
                    if (ArrivalTime.HasValue)
                    {
                        ArrivalTime = value.Value.Date.Add(ArrivalTime.Value.TimeOfDay);
                    }
                    else
                    {
                        ArrivalTime = value.Value.Date;
                    }
                }
            }
        }

        [NotMapped]
        [Display(Name = "Giờ đến")]
        public TimeSpan? ArrivalTimeOnly
        {
            get => ArrivalTime?.TimeOfDay;
            set
            {
                if (value.HasValue)
                {
                    if (ArrivalTime.HasValue)
                    {
                        ArrivalTime = ArrivalTime.Value.Date.Add(value.Value);
                    }
                    else
                    {
                        // Nếu chưa có ArrivalTime, dùng DepartureTime.Date làm mặc định
                        ArrivalTime = DepartureTime.Date.Add(value.Value);
                    }
                }
            }
        }

        [Display(Name = "Giá vé bán")]
        [DataType(DataType.Currency)]
        public decimal? Price { get; set; }

        [Display(Name = "Đang hoạt động")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Trạng thái")]
        [StringLength(20)]
        public string? Status { get; set; } = "MoBan";     // MoBan, DaChay, Huy

        [Display(Name = "Ghi chú")]
        [StringLength(500)]
        public string? Notes { get; set; }

        // Tùy chọn: tài xế, phụ xe
        [Display(Name = "Tài xế")]
        public int? DriverId { get; set; }

        [Display(Name = "Phụ xe")]
        public int? AssistantId { get; set; }

        // Bến xe: điểm đón và điểm trả
        [Display(Name = "Bến xe đi")]
        public int? DepartureStationId { get; set; }

        [ForeignKey(nameof(DepartureStationId))]
        public BusStation? DepartureStation { get; set; }

        [Display(Name = "Bến xe đến")]
        public int? ArrivalStationId { get; set; }

        [ForeignKey(nameof(ArrivalStationId))]
        public BusStation? ArrivalStation { get; set; }
    }
}

