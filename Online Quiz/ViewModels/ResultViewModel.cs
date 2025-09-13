using Online_Quiz.Models.ViewModels;
using System.Collections.Generic;

namespace Online_Quiz.ViewModels
{
    public class ResultViewModel
    {
        public int QuizId { get; set; }
        public string QuizTitle { get; set; } = string.Empty;
        public int Score { get; set; }
        public int TotalQuestions { get; set; }
        public List<ResultQuestionViewModel> Questions { get; set; } = new List<ResultQuestionViewModel>();
    }
}
