using System.ComponentModel.DataAnnotations;

namespace Lab14.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 50 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Age is required.")]
        [Range(18, 60, ErrorMessage = "Age must be between 18 and 60.")]
        public int? Age { get; set; }

        [Range(10000.0, 500000.0, ErrorMessage = "Salary must be between 10,000 and 500,000.")]
        public double Salary { get; set; }

        [Required(ErrorMessage = "Phone is required.")]
        [RegularExpression(@"^9[78]\d{8}$", ErrorMessage = "Enter a valid 10-digit mobile number (98xxxxxxxx).")]
        public string Phone { get; set; } = string.Empty;
    }
}