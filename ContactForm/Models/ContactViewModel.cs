using System.ComponentModel.DataAnnotations;

namespace ContactForm.Models
{
    public class ContactViewModel
    {
        [Required]
        [StringLength(30, ErrorMessage = "Name cannot be longer than 30 characters.")]
        [MinLength(3, ErrorMessage = "Name must be at least 3 characters long.")]
        public string Name { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string Email { get; set; }

        [Required]
        public string Subject { get; set; }

        [Required]
        [StringLength(500, ErrorMessage = "Message cannot be longer than 500 characters.")]
        [MinLength(10, ErrorMessage = "Message must be at least 10 characters long.")]
        public string Message { get; set; }

        [Range(typeof(bool), "true", "true", ErrorMessage = "You must agree to the terms and conditions.")]
        public bool Agree { get; set; }
    }
}
