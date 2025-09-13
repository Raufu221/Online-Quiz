using System.ComponentModel.DataAnnotations;

namespace Online_Quiz.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required, StringLength(120)]
        public string Name { get; set; } = "";

        [Required, StringLength(150)]
        public string Email { get; set; } = "";

        [Required]
        public string PasswordHash { get; set; } = "";

        // NEW: To manage active/block status
        public bool IsActive { get; set; } = true;
    }
}
