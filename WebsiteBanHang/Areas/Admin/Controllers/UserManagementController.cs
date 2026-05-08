using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebsiteBanHang.Models;

namespace WebsiteBanHang.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class UserManagementController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UserManagementController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IActionResult> Customers()
        {
            var customers = await _userManager.GetUsersInRoleAsync(SD.Role_Customer);
            return View(customers);
        }

        public async Task<IActionResult> Employees()
        {
            var employees = await _userManager.GetUsersInRoleAsync(SD.Role_Employee);
            var admins = await _userManager.GetUsersInRoleAsync(SD.Role_Admin);
            
            // Combine both lists for the employees view
            var allEmployees = employees.Concat(admins).ToList();
            
            return View(allEmployees);
        }
    }
}
