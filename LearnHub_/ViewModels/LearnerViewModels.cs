using LearnHub.Models;

namespace LearnHub.ViewModels;

public record SubjectProgressItem(string SubjectName, int CompletionPercentage, int CompletedQuizzes, int TotalQuizzes);
public record RecentQuizAttemptItem(int AttemptID, string SubjectName, string QuizTitle, int Score, int TotalQuestions, DateTime DateTaken);
public record ProgressDetailItem(string SubjectName, string LessonTitle, string Status, string QuizScore);

public class LearnerDashboardViewModel
{
    public string LearnerName { get; set; } = string.Empty;
    public int CompletedLessons { get; set; }
    public int QuizAttempts { get; set; }
    public int AverageScore { get; set; }
    public int SubjectsAvailable { get; set; }
    public int TotalLessons { get; set; }
    public List<SubjectProgressItem> SubjectProgress { get; set; } = new();
    public List<RecentQuizAttemptItem> RecentQuizAttempts { get; set; } = new();
}

public class LessonsViewModel
{
    public List<Subject> Subjects { get; set; } = new();
}

public class QuizListViewModel
{
    public List<Quiz> Quizzes { get; set; } = new();
}

public class QuizTakeViewModel
{
    public Quiz Quiz { get; set; } = new();
}

public class QuizResultViewModel
{
    public int AttemptID { get; set; }
    public string QuizTitle { get; set; } = string.Empty;
    public DateTime DateTaken { get; set; }
    public int Score { get; set; }
    public int TotalQuestions { get; set; }
    public int Percentage { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class ProgressViewModel
{
    public List<SubjectProgressItem> SubjectProgress { get; set; } = new();
    public List<ProgressDetailItem> ProgressDetails { get; set; } = new();
}
