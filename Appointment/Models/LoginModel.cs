using System.ComponentModel.DataAnnotations;

namespace Appointment.Models
{
    public class LoginModel
    {
        [Required(ErrorMessage = "Enter your email.")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Enter a password.")]
        [MinLength(8, ErrorMessage = "Password should be atleast 8 characters.")]
        public string Password { get; set; }
    }
}
