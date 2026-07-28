using LearnHub.Data;
using LearnHub.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LearnHub.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _db;

        public AdminController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Dashboard()
        {
            var model = new AdminDashboardViewModel
            {
                TotalUsers = await _db.Users.CountAsync(),
                TotalLessons = await _db.Lessons.CountAsync(),
                TotalQuizzes = await _db.Quizzes.CountAsync(),
                TotalQuestions = await _db.Questions.CountAsync()
            };

            return View(model);
        }

        public async Task<IActionResult> ManageUsers() =>
            View(await _db.Users.OrderBy(u => u.UserID).ToListAsync());

        public async Task<IActionResult> ManageLessons() =>
            View(new ManageLessonsViewModel
            {
                Lessons = await _db.Lessons.Include(l => l.Subject).OrderBy(l => l.SubjectID).ThenBy(l => l.ChapterNumber).ToListAsync()
            });

        public async Task<IActionResult> ManageQuizzes() =>
            View(new ManageQuizzesViewModel
            {
                Quizzes = await _db.Quizzes.Include(q => q.Lesson).ThenInclude(l => l!.Subject).OrderBy(q => q.QuizID).ToListAsync()
            });

        public async Task<IActionResult> ManageQuestions() =>
            View(new ManageQuestionsViewModel
            {
                Questions = await _db.Questions.Include(q => q.Quiz).OrderBy(q => q.QuestionID).ToListAsync()
            });
    }
}
