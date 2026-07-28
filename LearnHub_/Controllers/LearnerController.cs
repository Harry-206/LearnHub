using System.Security.Claims;
using LearnHub.Data;
using LearnHub.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LearnHub.Controllers
{
    [Authorize(Roles = "Learner")]
    public class LearnerController : Controller
    {
        private readonly AppDbContext _db;
        private readonly PasswordHasher<Models.User> _passwordHasher = new();

        public LearnerController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Dashboard()
        {
            var userId = CurrentUserId();
            var attempts = await _db.QuizAttempts
                .Include(a => a.Quiz).ThenInclude(q => q!.Lesson).ThenInclude(l => l!.Subject)
                .Where(a => a.UserID == userId)
                .OrderByDescending(a => a.DateTaken)
                .ToListAsync();

            var progress = await BuildSubjectProgress(userId);
            var questionCounts = await _db.Questions
                .GroupBy(q => q.QuizID)
                .Select(g => new { QuizID = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.QuizID, x => x.Count);
            var average = attempts.Count == 0
                ? 0
                : (int)Math.Round(attempts.Average(a => Percentage(a.Score, questionCounts.GetValueOrDefault(a.QuizID))));

            var model = new LearnerDashboardViewModel
            {
                LearnerName = User.Identity?.Name ?? "Learner",
                CompletedLessons = progress.Sum(p => p.CompletedQuizzes),
                QuizAttempts = attempts.Count,
                AverageScore = average,
                SubjectsAvailable = await _db.Subjects.CountAsync(),
                TotalLessons = await _db.Lessons.CountAsync(),
                SubjectProgress = progress,
                RecentQuizAttempts = attempts.Take(5).Select(a => new RecentQuizAttemptItem(
                    a.AttemptID,
                    a.Quiz?.Lesson?.Subject?.SubjectName ?? "",
                    a.Quiz?.QuizTitle ?? "",
                    a.Score,
                    questionCounts.GetValueOrDefault(a.QuizID),
                    a.DateTaken)).ToList()
            };

            return View(model);
        }

        public async Task<IActionResult> Lessons()
        {
            var model = new LessonsViewModel
            {
                Subjects = await _db.Subjects
                    .Include(s => s.Lessons.OrderBy(l => l.ChapterNumber))
                    .OrderBy(s => s.SubjectName)
                    .ToListAsync()
            };

            return View(model);
        }

        public async Task<IActionResult> EnglishLesson(string? topic)
        {
            var lesson = await FindLegacyLesson("English", topic);
            return lesson == null ? RedirectToAction(nameof(Lessons)) : RedirectToAction(nameof(LessonDetails), new { id = lesson.LessonID });
        }

        public async Task<IActionResult> MathLesson(string? topic)
        {
            var lesson = await FindLegacyLesson("Mathematics", topic);
            return lesson == null ? RedirectToAction(nameof(Lessons)) : RedirectToAction(nameof(LessonDetails), new { id = lesson.LessonID });
        }

        public async Task<IActionResult> LessonDetails(int id)
        {
            var lesson = await _db.Lessons
                .Include(l => l.Subject)
                .Include(l => l.Quizzes)
                .FirstOrDefaultAsync(l => l.LessonID == id);

            return lesson == null ? NotFound() : View(lesson);
        }

        [HttpGet]
        public async Task<IActionResult> Quiz(int? id)
        {
            if (id == null)
            {
                return View("QuizList", new QuizListViewModel
                {
                    Quizzes = await _db.Quizzes
                        .Include(q => q.Lesson).ThenInclude(l => l!.Subject)
                        .Include(q => q.Questions)
                        .OrderBy(q => q.Lesson!.Subject!.SubjectName)
                        .ThenBy(q => q.Lesson!.ChapterNumber)
                        .ToListAsync()
                });
            }

            var quiz = await _db.Quizzes
                .Include(q => q.Lesson).ThenInclude(l => l!.Subject)
                .Include(q => q.Questions.OrderBy(question => question.QuestionID))
                .FirstOrDefaultAsync(q => q.QuizID == id);

            return quiz == null ? NotFound() : View(new QuizTakeViewModel { Quiz = quiz });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitQuiz(int quizId, IFormCollection form)
        {
            var quiz = await _db.Quizzes
                .Include(q => q.Lesson)
                .Include(q => q.Questions)
                .FirstOrDefaultAsync(q => q.QuizID == quizId);

            if (quiz == null)
            {
                return NotFound();
            }

            if (!quiz.Questions.Any())
            {
                ModelState.AddModelError(string.Empty, "This quiz does not have any questions yet.");
                return View("Quiz", new QuizTakeViewModel { Quiz = quiz });
            }

            if (quiz.Questions.Any(q => !form.ContainsKey($"Answers[{q.QuestionID}]")))
            {
                ModelState.AddModelError(string.Empty, "Please answer all questions before submitting the quiz.");
                return View("Quiz", new QuizTakeViewModel { Quiz = quiz });
            }

            var validAnswers = new[] { "A", "B", "C", "D" };
            if (quiz.Questions.Any(q => !validAnswers.Contains(form[$"Answers[{q.QuestionID}]"].ToString(), StringComparer.OrdinalIgnoreCase)))
            {
                ModelState.AddModelError(string.Empty, "One or more answers are invalid. Please try again.");
                return View("Quiz", new QuizTakeViewModel { Quiz = quiz });
            }

            var score = quiz.Questions.Count(q =>
                string.Equals(form[$"Answers[{q.QuestionID}]"].ToString(), q.CorrectAnswer, StringComparison.OrdinalIgnoreCase));

            var attempt = new Models.QuizAttempt
            {
                UserID = CurrentUserId(),
                QuizID = quizId,
                Score = score,
                DateTaken = DateTime.Now
            };

            _db.QuizAttempts.Add(attempt);
            await _db.SaveChangesAsync();
            await UpdateProgress(CurrentUserId(), quiz.Lesson!.SubjectID);

            return RedirectToAction(nameof(QuizResult), new { attemptId = attempt.AttemptID });
        }

        public async Task<IActionResult> QuizResult(int attemptId)
        {
            var userId = CurrentUserId();
            var attempt = await _db.QuizAttempts
                .Include(a => a.Quiz).ThenInclude(q => q!.Questions)
                .FirstOrDefaultAsync(a => a.AttemptID == attemptId && a.UserID == userId);

            if (attempt == null)
            {
                return Forbid();
            }

            var total = attempt.Quiz?.Questions.Count ?? 0;
            var percentage = Percentage(attempt.Score, total);
            var model = new QuizResultViewModel
            {
                AttemptID = attempt.AttemptID,
                QuizTitle = attempt.Quiz?.QuizTitle ?? "Quiz",
                DateTaken = attempt.DateTaken,
                Score = attempt.Score,
                TotalQuestions = total,
                Percentage = percentage,
                Status = percentage >= 50 ? "Passed" : "Review"
            };

            return View(model);
        }

        public async Task<IActionResult> Progress()
        {
            var userId = CurrentUserId();
            var subjectProgress = await BuildSubjectProgress(userId);
            var attempts = await _db.QuizAttempts
                .Include(a => a.Quiz).ThenInclude(q => q!.Lesson).ThenInclude(l => l!.Subject)
                .Where(a => a.UserID == userId)
                .OrderByDescending(a => a.DateTaken)
                .ToListAsync();

            return View(new ProgressViewModel
            {
                SubjectProgress = subjectProgress,
                ProgressDetails = attempts.Select(a => new ProgressDetailItem(
                    a.Quiz?.Lesson?.Subject?.SubjectName ?? "",
                    a.Quiz?.Lesson?.Title ?? "",
                    "Completed",
                    $"{a.Score}/{_db.Questions.Count(q => q.QuizID == a.QuizID)}")).ToList()
            });
        }

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var user = await _db.Users.FindAsync(CurrentUserId());
            if (user == null)
            {
                return NotFound();
            }

            return View(new ProfileViewModel
            {
                FullName = $"{user.FirstName} {user.LastName}".Trim(),
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                GradeLevel = user.GradeLevel,
                Bio = user.Bio
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            var user = await _db.Users.FindAsync(CurrentUserId());
            if (user == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var nameParts = model.FullName.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            user.FirstName = nameParts.ElementAtOrDefault(0) ?? model.FullName.Trim();
            user.LastName = nameParts.ElementAtOrDefault(1) ?? "";
            user.PhoneNumber = model.PhoneNumber;
            user.GradeLevel = model.GradeLevel;
            user.Bio = model.Bio;

            if (!string.IsNullOrWhiteSpace(model.Password))
            {
                user.PasswordHash = _passwordHasher.HashPassword(user, model.Password);
            }

            await _db.SaveChangesAsync();
            await RefreshUserClaims(user);

            TempData["ProfileMessage"] = "Profile updated successfully.";
            return RedirectToAction(nameof(Profile));
        }

        public IActionResult FinalAssessment() => RedirectToAction(nameof(Quiz));

        private int CurrentUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

        private async Task<List<SubjectProgressItem>> BuildSubjectProgress(int userId)
        {
            var subjects = await _db.Subjects.Include(s => s.Lessons).ThenInclude(l => l.Quizzes).ToListAsync();
            var attemptedQuizIds = await _db.QuizAttempts.Where(a => a.UserID == userId).Select(a => a.QuizID).Distinct().ToListAsync();

            return subjects.Select(subject =>
            {
                var quizIds = subject.Lessons.SelectMany(l => l.Quizzes).Select(q => q.QuizID).ToList();
                var completed = quizIds.Count(attemptedQuizIds.Contains);
                var total = quizIds.Count;
                var percentage = total == 0 ? 0 : (int)Math.Round((double)completed / total * 100);
                return new SubjectProgressItem(subject.SubjectName, percentage, completed, total);
            }).ToList();
        }

        private async Task UpdateProgress(int userId, int subjectId)
        {
            var subject = await _db.Subjects.Include(s => s.Lessons).ThenInclude(l => l.Quizzes).FirstAsync(s => s.SubjectID == subjectId);
            var quizIds = subject.Lessons.SelectMany(l => l.Quizzes).Select(q => q.QuizID).ToList();
            var completed = await _db.QuizAttempts.Where(a => a.UserID == userId && quizIds.Contains(a.QuizID)).Select(a => a.QuizID).Distinct().CountAsync();
            var percentage = quizIds.Count == 0 ? 0 : (int)Math.Round((double)completed / quizIds.Count * 100);

            var progress = await _db.Progress.FirstOrDefaultAsync(p => p.UserID == userId && p.SubjectID == subjectId);
            if (progress == null)
            {
                _db.Progress.Add(new Models.Progress { UserID = userId, SubjectID = subjectId, CompletionPercentage = percentage, LatestAccessedDate = DateTime.Now });
            }
            else
            {
                progress.CompletionPercentage = percentage;
                progress.LatestAccessedDate = DateTime.Now;
            }

            await _db.SaveChangesAsync();
        }

        private async Task<Models.Lesson?> FindLegacyLesson(string subject, string? topic)
        {
            var lessons = await _db.Lessons.Include(l => l.Subject).Where(l => l.Subject!.SubjectName == subject).OrderBy(l => l.ChapterNumber).ToListAsync();
            return topic switch
            {
                "vocabulary" => lessons.FirstOrDefault(l => l.Title.Contains("Vocabulary")),
                "reading" => lessons.FirstOrDefault(l => l.Title.Contains("Reading")),
                "geometry" => lessons.FirstOrDefault(l => l.Title.Contains("Geometry")),
                "numbersOperations" => lessons.FirstOrDefault(l => l.Title.Contains("Number")),
                _ => lessons.FirstOrDefault()
            };
        }

        private static int Percentage(int score, int total) =>
            total == 0 ? 0 : (int)Math.Round((double)score / total * 100);

        private async Task RefreshUserClaims(Models.User user)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.UserID.ToString()),
                new(ClaimTypes.Email, user.Email),
                new(ClaimTypes.Name, $"{user.FirstName} {user.LastName}".Trim()),
                new(ClaimTypes.Role, user.Role)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                new AuthenticationProperties { IsPersistent = true });
        }
    }
}
