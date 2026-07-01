using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrafficViolationMVC.Data;
using TrafficViolationMVC.Models;
using TrafficViolationMVC.ViewModels;

namespace TrafficViolationMVC.Controllers
{
    [Authorize]
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _hostEnvironment;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReportsController(
            ApplicationDbContext context, 
            IWebHostEnvironment hostEnvironment,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _hostEnvironment = hostEnvironment;
            _userManager = userManager;
        }

        // GET: Reports/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.VehicleTypeId = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(
                await _context.VehicleTypes.ToListAsync(), "Id", "Name");
            
            return View(new ReportCreateViewModel());
        }

        // POST: Reports/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ReportCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                // 1. Basic violation record
                var currentUserId = _userManager.GetUserId(User);
                var vehicle = new Vehicle
                {
                    BienSoXe = model.BienSoXe,
                    ThoiGianViPham = model.ThoiGianViPham,
                    NoiDung = model.NoiDung,
                    VehicleTypeId = model.VehicleTypeId,
                    TrangThai = false,
                    ApplicationUserId = currentUserId
                };

                _context.Add(vehicle);
                await _context.SaveChangesAsync();

                // 2. Process Multi-File Upload
                if (model.ImageFiles != null && model.ImageFiles.Any())
                {
                    string uploadsFolder = Path.Combine(_hostEnvironment.WebRootPath, "uploads", "vehicles");
                    if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                    bool hasMain = false;
                    foreach (var file in model.ImageFiles)
                    {
                        if (file.Length > 0)
                        {
                            string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };
                            string extension = Path.GetExtension(file.FileName).ToLower();

                            if (allowedExtensions.Contains(extension))
                            {
                                string uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
                                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                                using (var fileStream = new FileStream(filePath, FileMode.Create))
                                {
                                    await file.CopyToAsync(fileStream);
                                }

                                var vehicleImage = new VehicleImage
                                {
                                    VehicleId = vehicle.Id,
                                    ImagePath = "/uploads/vehicles/" + uniqueFileName,
                                    IsMain = !hasMain // First valid image is Main
                                };
                                hasMain = true;

                                _context.VehicleImages.Add(vehicleImage);
                            }
                        }
                    }
                    await _context.SaveChangesAsync();
                }

                TempData["SuccessMessage"] = "Gửi phản ánh vi phạm thành công! Cám ơn bạn.";
                return RedirectToAction(nameof(Create));
            }

            ViewBag.VehicleTypeId = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(
                await _context.VehicleTypes.ToListAsync(), "Id", "Name", model.VehicleTypeId);
            
            return View(model);
        }
    }
}
