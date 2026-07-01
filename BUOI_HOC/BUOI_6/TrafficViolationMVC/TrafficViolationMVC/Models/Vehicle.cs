using System.ComponentModel.DataAnnotations;

namespace TrafficViolationMVC.Models
{
    public class Vehicle
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Biển số xe là bắt buộc")]
        [RegularExpression(@"^[0-9]{2}[A-Z][0-9]-[0-9]{4,5}$", ErrorMessage = "Biển số xe không đúng định dạng (Ví dụ: 59C1-12345)")]
        [Display(Name = "Biển số xe")]
        public string BienSoXe { get; set; }

        [Required(ErrorMessage = "Thời gian vi phạm là bắt buộc")]
        [Display(Name = "Thời gian vi phạm")]
        public DateTime ThoiGianViPham { get; set; }

        [Required(ErrorMessage = "Nội dung vi phạm là bắt buộc")]
        [Display(Name = "Nội dung vi phạm")]
        public string NoiDung { get; set; }

        [Display(Name = "Trạng thái")]
        public bool TrangThai { get; set; } = false;

        // Foreign Key to VehicleType
        [Required(ErrorMessage = "Vui lòng chọn loại phương tiện")]
        [Display(Name = "Loại phương tiện")]
        public int VehicleTypeId { get; set; }
        public VehicleType? VehicleType { get; set; }

        // Traceability (Who reported this?)
        public string? ApplicationUserId { get; set; }
        public ApplicationUser? ApplicationUser { get; set; }

        // Relationship (1-n with images)
        public ICollection<VehicleImage>? VehicleImages { get; set; }
    }
}
