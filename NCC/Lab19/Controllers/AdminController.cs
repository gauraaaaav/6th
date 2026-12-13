using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lab19.Controllers
{
    public class AdminController : Controller
    {
        [Authorize]                       // any logged-in user
        public IActionResult Profile()
        {
            return Content($"You are logged in as {User.Identity?.Name}. In Admin role: {User.IsInRole("Admin")}");
        }

        [Authorize(Roles = "Admin")]      // Admin role only
        public IActionResult Dashboard()
        {
            return View();
        }

        [AllowAnonymous]                  // everyone
        public IActionResult PublicInfo()
        {
            return Content("Public page - no login needed.");
        }
    }
}