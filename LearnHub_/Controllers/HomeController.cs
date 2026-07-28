using LearnHub.Data;
using LearnHub.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LearnHub.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;

        public HomeController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var model = new HomeIndexViewModel
            {
                SubjectCount = await _db.Subjects.CountAsync(),
                LessonCount = await _db.Lessons.CountAsync(),
                QuizCount = await _db.Quizzes.CountAsync(),
                Subjects = await BuildSubjectOverview().ToListAsync()
            };

            return View(model);
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        public async Task<IActionResult> Subjects()
        {
            return View(new SubjectsPageViewModel
            {
                Subjects = await BuildSubjectOverview().ToListAsync()
            });
        }

        private IQueryable<SubjectOverviewItem> BuildSubjectOverview()
        {
            return _db.Subjects
                .OrderBy(s => s.SubjectName)
                .Select(s => new SubjectOverviewItem(
                    s.SubjectID,
                    s.SubjectName,
                    s.Lessons.Count,
                    s.Lessons.SelectMany(l => l.Quizzes).Count(),
                    s.SubjectName == "English"
                        ? "Grammar, vocabulary, reading, writing, and comprehension practice."
                        : s.SubjectName == "Mathematics"
                            ? "Algebra, geometry, fractions, percentages, measurement, and data handling."
                            : "Structured lessons, quizzes, and progress tracking for this subject."));
        }
    }
}
