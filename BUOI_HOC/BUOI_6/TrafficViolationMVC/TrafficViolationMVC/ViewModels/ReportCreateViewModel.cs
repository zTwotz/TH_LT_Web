using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

namespace TrafficViolationMVC.ViewModels
{
    public class ReportCreateViewModel
    {
        [Required(ErrorMessage = "Biển số xe là bắt buộc")]
        [RegularExpression(@"^[0-9]{2}[A-Z][0-9]-[0-9]{4,5}$", ErrorMessage = "Biển số xe không đúng định dạng (Ví dụ: 59C1-12345)")]
        [Display(Name = "Biển số xe")]
        public string BienSoXe { get; set; } = string.Empty;

        [Required(ErrorMessage = "Thời gian vi phạm là bắt buộc")]
        [Display(Name = "Thời gian vi phạm")]
        public DateTime ThoiGianViPham { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Nội dung vi phạm là bắt buộc")]
        [Display(Name = "Nội dung vi phạm")]
        public string NoiDung { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn loại phương tiện")]
        [Display(Name = "Loại phương tiện")]
        public int VehicleTypeId { get; set; }

        [Display(Name = "Chọn các ảnh minh chứng (Cần chọn ít nhất 1 ảnh)")]
        public List<IFormFile>? ImageFiles { get; set; }
    }
}
