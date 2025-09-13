using System.ComponentModel.DataAnnotations;

namespace Online_Quiz.Models
{
    public class StudentAnswer
    {
        public int Id { get; set; }

        public int StudentId { get; set; }
        public Student? Student { get; set; }

        public int QuizId { get; set; }
        public Quiz? Quiz { get; set; }

        public int QuestionId { get; set; }
        public Question? Question { get; set; }

        // One of "A","B","C","D"
        public string? Answer { get; set; }

        // 1 = correct, 0 = incorrect
        public int Score { get; set; }

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    }
}
