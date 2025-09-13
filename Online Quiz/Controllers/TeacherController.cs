using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Online_Quiz.Data;
using Online_Quiz.Models;
using Online_Quiz.Models.ViewModels;

namespace Online_Quiz.Controllers
{
    [Authorize(Roles = "Teacher")]
    public class TeacherController : Controller
    {
        private readonly ApplicationDbContext _db;

        public TeacherController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: Teacher Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var quizzes = await _db.Quizzes
                .Include(q => q.Questions)
                .OrderByDescending(q => q.CreatedAt)
                .ToListAsync();
            return View(quizzes);
        }

        // GET: Create Quiz
        public IActionResult CreateQuiz() => View();

        // POST: Create Quiz
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateQuiz(Quiz quiz)
        {
            if (!ModelState.IsValid) return View(quiz);

            quiz.CreatedAt = DateTime.UtcNow;
            _db.Quizzes.Add(quiz);
            await _db.SaveChangesAsync();

            return RedirectToAction("AddQuestions", new { quizId = quiz.Id });
        }

        // GET: Add Questions
        public async Task<IActionResult> AddQuestions(int quizId)
        {
            var quiz = await _db.Quizzes.FindAsync(quizId);
            if (quiz == null) return NotFound();

            var vm = new AddQuestionViewModel { QuizId = quizId };
            ViewBag.QuizTitle = quiz.Title;
            return View(vm);
        }

        // POST: Add Question
        [HttpPost]
        public IActionResult AddQuestion(AddQuestionViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var question = new Question
            {
                QuizId = model.QuizId,
                Text = model.Text,
                OptionA = model.OptionA,
                OptionB = model.OptionB,
                OptionC = model.OptionC,
                OptionD = model.OptionD,
                CorrectOption = model.CorrectOption
            };

            _db.Questions.Add(question);
            _db.SaveChanges();

            TempData["Success"] = "Question added successfully!";
            return RedirectToAction("QuizDetails", new { quizId = model.QuizId });
        }

        // GET: Edit Question
        [HttpGet]
        public IActionResult EditQuestion(int id)
        {
            var question = _db.Questions.Find(id);
            if (question == null) return NotFound();

            var vm = new AddQuestionViewModel
            {
                QuizId = question.QuizId,
                Text = question.Text,
                OptionA = question.OptionA,
                OptionB = question.OptionB,
                OptionC = question.OptionC,
                OptionD = question.OptionD,
                CorrectOption = question.CorrectOption
            };

            ViewBag.QuizTitle = _db.Quizzes.Find(question.QuizId)?.Title;
            return View(vm);
        }

        // POST: Edit Question
        [HttpPost]
        public IActionResult EditQuestion(int id, AddQuestionViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var question = _db.Questions.Find(id);
            if (question == null) return NotFound();

            question.Text = model.Text;
            question.OptionA = model.OptionA;
            question.OptionB = model.OptionB;
            question.OptionC = model.OptionC;
            question.OptionD = model.OptionD;
            question.CorrectOption = model.CorrectOption;

            _db.Questions.Update(question);
            _db.SaveChanges();

            TempData["Success"] = "Question updated successfully!";
            return RedirectToAction("QuizDetails", new { quizId = model.QuizId });
        }

        // POST: Delete Question
        [HttpPost]
        public IActionResult DeleteQuestion(int id)
        {
            var question = _db.Questions.Find(id);
            if (question == null) return NotFound();

            var quizId = question.QuizId;
            _db.Questions.Remove(question);
            _db.SaveChanges();

            TempData["Success"] = "Question deleted successfully!";
            return RedirectToAction("QuizDetails", new { quizId });
        }

        // GET: Quiz Details
        public async Task<IActionResult> QuizDetails(int quizId)
        {
            var quiz = await _db.Quizzes
                .Include(q => q.Questions)
                .FirstOrDefaultAsync(q => q.Id == quizId);
            if (quiz == null) return NotFound();

            return View(quiz);
        }

        // GET: Edit Quiz
        public async Task<IActionResult> EditQuiz(int quizId)
        {
            var quiz = await _db.Quizzes.FindAsync(quizId);
            if (quiz == null) return NotFound();
            return View(quiz);
        }

        // POST: Edit Quiz
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> EditQuiz(Quiz quiz)
        {
            if (!ModelState.IsValid) return View(quiz);

            var existing = await _db.Quizzes.FindAsync(quiz.Id);
            if (existing == null) return NotFound();

            existing.Title = quiz.Title;
            existing.Description = quiz.Description;
            existing.TimeLimitMinutes = quiz.TimeLimitMinutes;

            await _db.SaveChangesAsync();
            TempData["Success"] = "Quiz updated successfully!";
            return RedirectToAction("Dashboard");
        }

        // POST: Delete Quiz
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteQuiz(int quizId)
        {
            var quiz = await _db.Quizzes.Include(q => q.Questions).FirstOrDefaultAsync(q => q.Id == quizId);
            if (quiz == null) return NotFound();

            _db.Questions.RemoveRange(quiz.Questions);
            _db.Quizzes.Remove(quiz);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Quiz deleted successfully!";
            return RedirectToAction("Dashboard");
        }

        // GET: Student Performance Analysis
        public async Task<IActionResult> StudentPerformance(int quizId)
        {
            var quiz = await _db.Quizzes
                .Include(q => q.Questions)
                .FirstOrDefaultAsync(q => q.Id == quizId);
            if (quiz == null) return NotFound();

            var performance = await _db.StudentAnswers
                .Where(sa => sa.QuizId == quizId)
                .GroupBy(sa => sa.Student)
                .Select(g => new StudentPerformanceViewModel
                {
                    StudentId = g.Key.Id,
                    StudentName = g.Key.Name,
                    TotalScore = g.Sum(x => x.Score),
                    TotalQuestions = quiz.Questions.Count,
                    MaxScore = quiz.Questions.Count
                })
                .ToListAsync();

            ViewBag.QuizTitle = quiz.Title;
            return View(performance);
        }

        // GET: Manage Students
        public async Task<IActionResult> ManageStudents()
        {
            var students = await _db.Students.ToListAsync();
            return View(students);
        }

        // POST: Toggle Student Access (Block/Unblock)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStudentAccess(int studentId)
        {
            var student = await _db.Students.FindAsync(studentId);
            if (student == null) return NotFound();

            student.IsActive = !student.IsActive;
            await _db.SaveChangesAsync();

            TempData["Success"] = student.IsActive ? "Student unblocked." : "Student blocked.";
            return RedirectToAction("ManageStudents");
        }
    }
}
