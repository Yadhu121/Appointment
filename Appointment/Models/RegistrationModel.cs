using System.ComponentModel.DataAnnotations;

namespace Appointment.Models
{
    public class RegistrationModel
    {
        [Required(ErrorMessage = "Enter your name.")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Enter your email.")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Enter your phone number.")]
        [MaxLength(10)]
        public string Phone {  get; set; }

        [Required(ErrorMessage = "Enter a password.")]
        [MinLength(8, ErrorMessage = "Password should be atleast 8 characters.")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Confirm your password.")]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; }

    }
}
