using Lab13.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab13.Controllers
{
    public class RegisterController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(RegisterModel model)
        {
            if (ModelState.IsValid)
            {
                ViewBag.Message = "Registration successful!";
            }

            return View(model);
        }
    }
}