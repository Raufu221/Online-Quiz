namespace Online_Quiz.Models.ViewModels
{
    public class StudentPerformanceViewModel
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = "";
        public int TotalScore { get; set; }
        public int MaxScore { get; set; }
        public int TotalQuestions { get; set; }
    }
}
