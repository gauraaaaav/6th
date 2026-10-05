using Lab16.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab16.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductsApiController : ControllerBase
    {
        private static readonly List<Product> _products = new()
        {
            new Product { Id = 1, Name = "Laptop", Price = 85000m },
            new Product { Id = 2, Name = "Mobile", Price = 32000m }
        };

        // GET api/products
        [HttpGet]
        public ActionResult<IEnumerable<Product>> GetAll() => Ok(_products);

        // GET api/products/1
        [HttpGet("{id:int}")]
        public ActionResult<Product> GetById(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound(new { message = "Product not found" });
            return Ok(product);
        }

        // POST api/products
        [HttpPost]
        public ActionResult<Product> Create([FromBody] Product product)
        {
            product.Id = _products.Count == 0 ? 1 : _products.Max(p => p.Id) + 1;
            _products.Add(product);
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }
    }
}