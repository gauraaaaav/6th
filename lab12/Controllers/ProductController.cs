using lab12.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab12.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop",       Category = "Electronics", Price = 85000m },
                new Product { Id = 2, Name = "Mobile",       Category = "Electronics", Price = 32000m },
                new Product { Id = 3, Name = "Office Chair", Category = "Furniture",   Price = 9500m },
                new Product { Id = 4, Name = "Notebook",     Category = "Stationery",  Price = 120m }
            };
            return View(products);
        }
    }
}