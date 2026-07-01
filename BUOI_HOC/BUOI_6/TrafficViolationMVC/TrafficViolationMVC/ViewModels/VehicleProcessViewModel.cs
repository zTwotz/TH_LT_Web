using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using TrafficViolationMVC.Models;

namespace TrafficViolationMVC.ViewModels
{
    public class VehicleProcessViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Biển số xe là bắt buộc")]
        [RegularExpression(@"^[0-9]{2}[A-Z][0-9]-[0-9]{4,5}$", ErrorMessage = "Biển số xe không đúng định dạng (Ví dụ: 59C1-12345)")]
        [Display(Name = "Biển số xe")]
        public string BienSoXe { get; set; } = string.Empty;

        [Required(ErrorMessage = "Thời gian vi phạm là bắt buộc")]
        [Display(Name = "Thời gian vi phạm")]
        public DateTime ThoiGianViPham { get; set; }

        [Required(ErrorMessage = "Nội dung vi phạm là bắt buộc")]
        [Display(Name = "Nội dung vi phạm")]
        public string NoiDung { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn loại phương tiện")]
        [Display(Name = "Loại phương tiện")]
        public int VehicleTypeId { get; set; }

        // Existing images to display/manage
        public List<VehicleImage> CurrentImages { get; set; } = new List<VehicleImage>();

        // New images to upload
        [Display(Name = "Bổ sung ảnh minh chứng")]
        public List<IFormFile>? NewImageFiles { get; set; }
    }
}
