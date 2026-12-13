using System.ComponentModel.DataAnnotations;

namespace Lab17.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Author is required.")]
        [StringLength(80)]
        public string Author { get; set; } = string.Empty;

        [Range(1.0, 100000.0, ErrorMessage = "Price must be between 1 and 100000.")]
        public decimal Price { get; set; }

        [Display(Name = "Published Year")]
        [Range(1000, 2100, ErrorMessage = "Enter a valid year.")]
        public int PublishedYear { get; set; }
    }
}