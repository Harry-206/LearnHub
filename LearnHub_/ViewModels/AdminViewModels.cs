using LearnHub.Models;

namespace LearnHub.ViewModels;

public class AdminDashboardViewModel
{
    public int TotalUsers { get; set; }
    public int TotalLessons { get; set; }
    public int TotalQuizzes { get; set; }
    public int TotalQuestions { get; set; }
}

public class ManageLessonsViewModel
{
    public List<Lesson> Lessons { get; set; } = new();
}

public class ManageQuizzesViewModel
{
    public List<Quiz> Quizzes { get; set; } = new();
}

public class ManageQuestionsViewModel
{
    public List<Question> Questions { get; set; } = new();
}
