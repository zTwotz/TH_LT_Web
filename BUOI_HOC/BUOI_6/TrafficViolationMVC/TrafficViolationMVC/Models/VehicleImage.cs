using System.ComponentModel.DataAnnotations;

namespace TrafficViolationMVC.Models
{
    public class VehicleImage
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Đường dẫn ảnh")]
        public string ImagePath { get; set; } = string.Empty;

        [Display(Name = "Ảnh đại diện")]
        public bool IsMain { get; set; } = false;

        // Navigation property
        public int VehicleId { get; set; }
        public Vehicle? Vehicle { get; set; }
    }
}
