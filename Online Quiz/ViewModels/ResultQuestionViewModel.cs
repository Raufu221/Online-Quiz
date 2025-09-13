namespace Online_Quiz.Models.ViewModels
{


    public class ResultQuestionViewModel
    {
        public string QuestionText { get; set; } = string.Empty;
        // Example: "C (Python)" or "No Answer"
        public string SelectedAnswer { get; set; } = string.Empty;
        // Example: "C (Python)"
        public string CorrectAnswer { get; set; } = string.Empty;

    }
}

