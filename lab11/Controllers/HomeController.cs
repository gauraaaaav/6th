using lab11.Models;
using lab11.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace lab11.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Structure()
        {
            var items = new List<FolderInfo>
            {
                new("Controllers/", "Controller classes that handle requests."),
                new("Models/", "Model classes that represent data."),
                new("Views/", "Razor views (.cshtml), one folder per controller."),
                new("Views/Shared/", "_Layout.cshtml and shared partial views."),
                new("wwwroot/", "Static files: css, js, lib, images."),
                new("Properties/launchSettings.json", "Development launch profiles."),
                new("Program.cs", "Entry point: services and middleware pipeline."),
                new("appsettings.json", "Configuration settings.")
            };
            return View(items);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}