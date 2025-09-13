using System.ComponentModel.DataAnnotations;

namespace Online_Quiz.Models.ViewModels
{
    public class RegisterStudentViewModel
    {
        [Required, StringLength(120)]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, DataType(DataType.Password)]
        public string Password { get; set; }

        [Required, DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; }
    }
}

