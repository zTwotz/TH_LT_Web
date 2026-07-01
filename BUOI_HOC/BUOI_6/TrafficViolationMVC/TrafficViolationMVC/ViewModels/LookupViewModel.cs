using TrafficViolationMVC.Models;

namespace TrafficViolationMVC.ViewModels
{
    public class LookupViewModel
    {
        public string? SearchPlate { get; set; }
        public List<Vehicle>? Violations { get; set; }
        public bool HasSearched { get; set; } = false;
    }
}
