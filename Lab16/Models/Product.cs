using System.ComponentModel.DataAnnotations;

namespace Lab16.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Range(1.0, 10000000.0)]
        public decimal Price { get; set; }
    }
}