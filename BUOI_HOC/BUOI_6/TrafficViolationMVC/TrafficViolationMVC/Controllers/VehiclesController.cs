using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrafficViolationMVC.Data;
using TrafficViolationMVC.Models;
using TrafficViolationMVC.ViewModels;

namespace TrafficViolationMVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class VehiclesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _hostEnvironment;

        public VehiclesController(ApplicationDbContext context, IWebHostEnvironment hostEnvironment)
        {
            _context = context;
            _hostEnvironment = hostEnvironment;
        }

        // GET: Vehicles
        public async Task<IActionResult> Index()
        {
            // Fetch violations including their images to display the Main one
            var violations = await _context.Vehicles
                .Include(v => v.VehicleType)
                .Include(v => v.VehicleImages)
                .OrderByDescending(v => v.Id)
                .ToListAsync();

            return View(violations);
        }

        // GET: Vehicles/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.VehicleTypeId = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(
                await _context.VehicleTypes.ToListAsync(), "Id", "Name");
            
            return View(new VehicleCreateViewModel());
        }

        // POST: Vehicles/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VehicleCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                var vehicle = new Vehicle
                {
                    BienSoXe = model.BienSoXe,
                    ThoiGianViPham = model.ThoiGianViPham,
                    NoiDung = model.NoiDung,
                    VehicleTypeId = model.VehicleTypeId,
                    TrangThai = true // Admin created is usually processed
                };

                _context.Add(vehicle);
                await _context.SaveChangesAsync();

                // Process Multi-File Upload
                if (model.ImageFiles != null && model.ImageFiles.Any())
                {
                    await SaveImages(vehicle.Id, model.ImageFiles);
                }

                return RedirectToAction(nameof(Index));
            }

            ViewBag.VehicleTypeId = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(
                await _context.VehicleTypes.ToListAsync(), "Id", "Name", model.VehicleTypeId);
            return View(model);
        }

        // GET: Vehicles/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var vehicle = await _context.Vehicles
                .Include(v => v.VehicleType)
                .Include(v => v.VehicleImages)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (vehicle == null) return NotFound();

            return View(vehicle);
        }

        // GET: Vehicles/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            return await Process(id); // Edit is effectively the same as Process in this context
        }

        // POST: Vehicles/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, VehicleProcessViewModel model)
        {
            return await Process(id, model);
        }

        // GET: Vehicles/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var vehicle = await _context.Vehicles
                .Include(v => v.VehicleType)
                .Include(v => v.VehicleImages)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (vehicle == null) return NotFound();

            return View(vehicle);
        }

        // POST: Vehicles/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var vehicle = await _context.Vehicles
                .Include(v => v.VehicleImages)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (vehicle == null) return NotFound();

            if (vehicle.VehicleImages != null)
            {
                foreach (var img in vehicle.VehicleImages)
                {
                    var filePath = Path.Combine(_hostEnvironment.WebRootPath, img.ImagePath.TrimStart('/'));
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }
            }

            _context.Vehicles.Remove(vehicle);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Vehicles/Process/5
        public async Task<IActionResult> Process(int? id)
        {
            if (id == null) return NotFound();

            var vehicle = await _context.Vehicles
                .Include(v => v.VehicleImages)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (vehicle == null) return NotFound();

            var viewModel = new VehicleProcessViewModel
            {
                Id = vehicle.Id,
                BienSoXe = vehicle.BienSoXe,
                ThoiGianViPham = vehicle.ThoiGianViPham,
                NoiDung = vehicle.NoiDung,
                VehicleTypeId = vehicle.VehicleTypeId,
                CurrentImages = vehicle.VehicleImages?.ToList() ?? new List<VehicleImage>()
            };

            ViewBag.VehicleTypeId = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(
                await _context.VehicleTypes.ToListAsync(), "Id", "Name", vehicle.VehicleTypeId);

            return View(viewModel);
        }

        // POST: Vehicles/Process/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Process(int id, VehicleProcessViewModel model)
        {
            if (id != model.Id) return NotFound();

            if (ModelState.IsValid)
            {
                var vehicle = await _context.Vehicles.FindAsync(id);
                if (vehicle == null) return NotFound();

                vehicle.BienSoXe = model.BienSoXe;
                vehicle.ThoiGianViPham = model.ThoiGianViPham;
                vehicle.NoiDung = model.NoiDung;
                vehicle.VehicleTypeId = model.VehicleTypeId;
                vehicle.TrangThai = true;

                _context.Update(vehicle);
                await _context.SaveChangesAsync();

                // Handle New Images
                if (model.NewImageFiles != null && model.NewImageFiles.Any())
                {
                    await SaveImages(vehicle.Id, model.NewImageFiles);
                }

                return RedirectToAction(nameof(Index));
            }

            ViewBag.VehicleTypeId = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(
                await _context.VehicleTypes.ToListAsync(), "Id", "Name", model.VehicleTypeId);
            return View(model);
        }

        // POST: Vehicles/DeleteImage/5
        [HttpPost]
        public async Task<IActionResult> DeleteImage(int id, string redirectAction = "Process")
        {
            var image = await _context.VehicleImages.FindAsync(id);
            if (image == null) return NotFound();

            int vehicleId = image.VehicleId;

            // Delete physical file
            var filePath = Path.Combine(_hostEnvironment.WebRootPath, image.ImagePath.TrimStart('/'));
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }

            _context.VehicleImages.Remove(image);
            await _context.SaveChangesAsync();

            // If we deleted the main image, pick another one to be main if possible
            if (image.IsMain)
            {
                var nextImage = await _context.VehicleImages
                    .Where(vi => vi.VehicleId == vehicleId)
                    .FirstOrDefaultAsync();
                
                if (nextImage != null)
                {
                    nextImage.IsMain = true;
                    await _context.SaveChangesAsync();
                }
            }

            return RedirectToAction(redirectAction, new { id = vehicleId });
        }

        private async Task SaveImages(int vehicleId, List<IFormFile> files)
        {
            string uploadsFolder = Path.Combine(_hostEnvironment.WebRootPath, "uploads", "vehicles");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

            // Check if there's already a main image
            bool alreadyHasMain = await _context.VehicleImages.AnyAsync(vi => vi.VehicleId == vehicleId && vi.IsMain);

            foreach (var file in files)
            {
                if (file.Length > 0)
                {
                    string uniqueName = Guid.NewGuid().ToString() + "_" + file.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueName);

                    using (var fs = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(fs);
                    }

                    _context.VehicleImages.Add(new VehicleImage
                    {
                        VehicleId = vehicleId,
                        ImagePath = "/uploads/vehicles/" + uniqueName,
                        IsMain = !alreadyHasMain
                    });
                    alreadyHasMain = true;
                }
            }
            await _context.SaveChangesAsync();
        }
    }
}
