using System.ComponentModel.DataAnnotations;
using handsOnLab.Filters;

namespace handsOnLab.Models
{
    public class Student
    {
        public int No { get; set; }

        [Required(ErrorMessage = "Age is required")]
        [Range(20, 40, ErrorMessage = "Age must be between 20 and 40")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name must contain only letters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [UniqueEmail]   // CUSTOM FILTER
        public string Email { get; set; }

        [Required(ErrorMessage = "Address is required")]
        [MinLength(3, ErrorMessage = "Address too short")]
        public string Address { get; set; }

        public bool IsEmailValidated { get; set; }
    }
}
