using System.ComponentModel.DataAnnotations;

namespace Online_Quiz.Models.ViewModels
{
    public class AddQuestionViewModel
    {
        public int QuizId { get; set; }

        [Required]
        public string Text { get; set; }

        [Required] public string OptionA { get; set; }
        [Required] public string OptionB { get; set; }
        [Required] public string OptionC { get; set; }
        [Required] public string OptionD { get; set; }

        [Required, StringLength(1)]
        public string CorrectOption { get; set; }
    }
}

