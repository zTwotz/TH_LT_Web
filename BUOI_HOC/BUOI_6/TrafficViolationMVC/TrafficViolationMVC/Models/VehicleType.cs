using System.ComponentModel.DataAnnotations;

namespace TrafficViolationMVC.Models
{
    public class VehicleType
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên loại phương tiện là bắt buộc")]
        [Display(Name = "Loại phương tiện")]
        public string Name { get; set; }

        // Navigation property
        public ICollection<Vehicle>? Vehicles { get; set; }
    }
}
