using Lab14.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab14.Controllers
{
    public class EmployeeController : Controller
    {
        private static readonly List<Employee> _employees = new();

        public IActionResult Index() => View(_employees);

        // /Employee/Create?server=true  -> client scripts not loaded (shows server-side validation)
        [HttpGet]
        public IActionResult Create(bool server = false)
        {
            ViewBag.ServerOnly = server;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Employee employee, bool server = false)
        {
            ViewBag.ServerOnly = server;

            // extra rule that exists only on the server
            if (!string.IsNullOrWhiteSpace(employee.Name) &&
                employee.Name.Trim().Equals("admin", StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError("Name", "The name 'admin' is reserved.");
            }

            if (!ModelState.IsValid)           // SERVER-SIDE validation
                return View(employee);

            employee.Id = _employees.Count + 1;
            _employees.Add(employee);
            TempData["Success"] = $"Employee {employee.Name} saved successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}