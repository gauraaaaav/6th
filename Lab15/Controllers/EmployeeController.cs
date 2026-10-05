using Microsoft.AspNetCore.Mvc;

namespace Lab15.Controllers
{
    public class EmployeeController : Controller
    {
        public IActionResult Details(int id)
        {
            ViewBag.EmployeeId = id;

            return View();
        }
    }
}