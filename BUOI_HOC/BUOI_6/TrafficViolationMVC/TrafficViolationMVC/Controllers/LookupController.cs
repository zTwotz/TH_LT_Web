using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrafficViolationMVC.Data;
using TrafficViolationMVC.ViewModels;

namespace TrafficViolationMVC.Controllers
{
    [AllowAnonymous]
    public class LookupController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LookupController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Lookup/Index?bienSo=59C1-12345
        public async Task<IActionResult> Index(string? bienSo)
        {
            var viewModel = new LookupViewModel
            {
                SearchPlate = bienSo,
                HasSearched = !string.IsNullOrEmpty(bienSo),
                Violations = new List<Models.Vehicle>()
            };

            if (viewModel.HasSearched)
            {
                viewModel.Violations = await _context.Vehicles
                    .Include(v => v.VehicleType)
                    .Include(v => v.VehicleImages)
                    .Where(v => v.BienSoXe.ToLower() == bienSo!.ToLower())
                    .OrderByDescending(v => v.ThoiGianViPham)
                    .ToListAsync();
            }

            return View(viewModel);
        }
    }
}
