using System.ComponentModel.DataAnnotations;

namespace Online_Quiz.Models
{
    public class Quiz
    {
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; } = "";

        [StringLength(1000)]
        public string Description { get; set; } = "";

        // time limit in minutes
        public int TimeLimitMinutes { get; set; } = 10;

        public bool IsPublished { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Question> Questions { get; set; } = new List<Question>();
    }
}
