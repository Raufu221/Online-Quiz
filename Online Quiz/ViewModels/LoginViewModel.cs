using System.ComponentModel.DataAnnotations;

namespace Online_Quiz.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, DataType(DataType.Password)]
        public string Password { get; set; }

        [Required]
        public string Role { get; set; }  // "Student" or "Teacher"
    }
}
