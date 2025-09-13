using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Online_Quiz.Data;
using Online_Quiz.Models;
using Online_Quiz.Models.ViewModels;
using Online_Quiz.ViewModels;
using System.Security.Claims;

namespace Online_Quiz.Controllers
{
    [Authorize(Roles = "Student")]
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Dashboard: list available quizzes and mark taken ones
        public async Task<IActionResult> Dashboard()
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (string.IsNullOrEmpty(userIdClaim)) return Challenge();
            var studentId = int.Parse(userIdClaim);

            var quizzes = await _context.Quizzes
                .Include(q => q.Questions)
                .Where(q => q.IsPublished)
                .OrderByDescending(q => q.CreatedAt)
                .ToListAsync();

            var takenQuizIds = await _context.StudentAnswers
                .Where(sa => sa.StudentId == studentId)
                .Select(sa => sa.QuizId)
                .Distinct()
                .ToListAsync();

            ViewBag.TakenQuizIds = takenQuizIds;
            return View(quizzes);
        }

        // GET: show quiz for taking
        public async Task<IActionResult> TakeQuiz(int quizId)
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (string.IsNullOrEmpty(userIdClaim)) return Challenge();
            var studentId = int.Parse(userIdClaim);

            var quiz = await _context.Quizzes
                .Include(q => q.Questions)
                .FirstOrDefaultAsync(q => q.Id == quizId);
            if (quiz == null) return NotFound();

            // Prevent retake if already submitted
            var alreadyTaken = await _context.StudentAnswers.AnyAsync(sa => sa.QuizId == quizId && sa.StudentId == studentId);
            if (alreadyTaken)
            {
                TempData["Error"] = "You have already taken this quiz.";
                return RedirectToAction(nameof(Dashboard));
            }

            // Track quiz attempt
            var attempt = await _context.QuizAttempts
                .FirstOrDefaultAsync(a => a.QuizId == quizId && a.StudentId == studentId);

            if (attempt == null)
            {
                attempt = new QuizAttempt
                {
                    QuizId = quizId,
                    StudentId = studentId,
                    StartedAt = DateTime.UtcNow
                };
                _context.QuizAttempts.Add(attempt);
                await _context.SaveChangesAsync();
            }
            else if (!attempt.IsSubmitted)
            {
                // This is the key part: prevent reloading from dashboard or leaving
                ViewBag.IsOngoing = true; // Pass info to the front-end
            }

            ViewBag.TimeLimit = quiz.TimeLimitMinutes * 60; // seconds
            return View(quiz);
        }

        // POST: submit quiz answers
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitQuiz(IFormCollection form)
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (string.IsNullOrEmpty(userIdClaim)) return Challenge();
            var studentId = int.Parse(userIdClaim);

            if (!int.TryParse(form["quizId"], out int quizId))
            {
                TempData["Error"] = "Quiz ID is invalid.";
                return RedirectToAction(nameof(Dashboard));
            }

            var quiz = await _context.Quizzes
                .Include(q => q.Questions)
                .FirstOrDefaultAsync(q => q.Id == quizId);
            if (quiz == null) return NotFound();

            // mark attempt as submitted
            var attempt = await _context.QuizAttempts
                .FirstOrDefaultAsync(a => a.QuizId == quizId && a.StudentId == studentId);
            if (attempt != null) attempt.IsSubmitted = true;

            // Collect answers
            var answers = new Dictionary<int, string>();
            foreach (var key in form.Keys)
            {
                if (key.StartsWith("answers["))
                {
                    var qidStr = key.Substring(8, key.Length - 9);
                    if (int.TryParse(qidStr, out int questionId))
                        answers[questionId] = form[key];
                }
            }

            answers ??= new Dictionary<int, string>();
            int score = 0;
            var questionResults = new List<ResultQuestionViewModel>();

            foreach (var question in quiz.Questions)
            {
                answers.TryGetValue(question.Id, out string selectedOption);

                string selectedText = selectedOption?.ToUpper() switch
                {
                    "A" => question.OptionA,
                    "B" => question.OptionB,
                    "C" => question.OptionC,
                    "D" => question.OptionD,
                    _ => "No Answer"
                };

                string correctText = question.CorrectOption?.ToUpper() switch
                {
                    "A" => question.OptionA,
                    "B" => question.OptionB,
                    "C" => question.OptionC,
                    "D" => question.OptionD,
                    _ => "Unknown"
                };

                bool isCorrect = !string.IsNullOrEmpty(selectedOption) &&
                                 selectedOption.ToUpper() == question.CorrectOption?.ToUpper();
                if (isCorrect) score++;

                _context.StudentAnswers.Add(new StudentAnswer
                {
                    StudentId = studentId,
                    QuizId = quiz.Id,
                    QuestionId = question.Id,
                    Answer = selectedOption ?? "No Answer",
                    Score = isCorrect ? 1 : 0,
                    SubmittedAt = DateTime.UtcNow
                });

                var sel = selectedOption != null ? $"{selectedOption.ToUpper()} ({selectedText})" : $"No Answer ({selectedText})";
                var corr = $"{(question.CorrectOption ?? "").ToUpper()} ({correctText})";

                questionResults.Add(new ResultQuestionViewModel
                {
                    QuestionText = question.Text,
                    SelectedAnswer = sel,
                    CorrectAnswer = corr
                });
            }

            await _context.SaveChangesAsync();

            var resultVm = new ResultViewModel
            {
                QuizId = quiz.Id,
                QuizTitle = quiz.Title,
                Score = score,
                TotalQuestions = quiz.Questions.Count,
                Questions = questionResults
            };

            return View("Result", resultVm);
        }

        // GET: show all taken quizzes
        public async Task<IActionResult> TakenQuizzes()
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (string.IsNullOrEmpty(userIdClaim)) return Challenge();
            var studentId = int.Parse(userIdClaim);

            var takenQuizIds = await _context.StudentAnswers
                .Where(sa => sa.StudentId == studentId)
                .Select(sa => sa.QuizId)
                .Distinct()
                .ToListAsync();

            var results = new List<ResultViewModel>();

            foreach (var qid in takenQuizIds)
            {
                var quiz = await _context.Quizzes
                    .Include(q => q.Questions)
                    .FirstOrDefaultAsync(q => q.Id == qid);
                if (quiz == null) continue;

                var studentAnswers = await _context.StudentAnswers
                    .Where(sa => sa.StudentId == studentId && sa.QuizId == qid)
                    .ToListAsync();

                var questionResults = new List<ResultQuestionViewModel>();
                foreach (var question in quiz.Questions)
                {
                    var sa = studentAnswers.FirstOrDefault(x => x.QuestionId == question.Id);
                    string selectedOption = sa?.Answer;
                    string selectedText = selectedOption?.ToUpper() switch
                    {
                        "A" => question.OptionA,
                        "B" => question.OptionB,
                        "C" => question.OptionC,
                        "D" => question.OptionD,
                        _ => "No Answer"
                    };

                    string correctText = question.CorrectOption?.ToUpper() switch
                    {
                        "A" => question.OptionA,
                        "B" => question.OptionB,
                        "C" => question.OptionC,
                        "D" => question.OptionD,
                        _ => "Unknown"
                    };

                    questionResults.Add(new ResultQuestionViewModel
                    {
                        QuestionText = question.Text,
                        SelectedAnswer = selectedOption != null ? $"{selectedOption.ToUpper()} ({selectedText})" : $"No Answer ({selectedText})",
                        CorrectAnswer = $"{(question.CorrectOption ?? "").ToUpper()} ({correctText})"
                    });
                }

                results.Add(new ResultViewModel
                {
                    QuizId = quiz.Id,
                    QuizTitle = quiz.Title,
                    Score = studentAnswers.Sum(x => x.Score),
                    TotalQuestions = quiz.Questions.Count,
                    Questions = questionResults
                });
            }

            return View(results);
        }
    }
}
