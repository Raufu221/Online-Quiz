using System.ComponentModel.DataAnnotations;

namespace Online_Quiz.Models
{
    public class QuizAttempt
    {
        [Key]
        public int Id { get; set; }
        public int QuizId { get; set; }
        public int StudentId { get; set; }
        public DateTime StartedAt { get; set; }
        public bool IsSubmitted { get; set; } = false;
    }
}
