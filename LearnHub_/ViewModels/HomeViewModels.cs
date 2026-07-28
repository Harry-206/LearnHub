namespace LearnHub.ViewModels;

public record SubjectOverviewItem(
    int SubjectID,
    string SubjectName,
    int LessonCount,
    int QuizCount,
    string Description);

public class HomeIndexViewModel
{
    public int SubjectCount { get; set; }
    public int LessonCount { get; set; }
    public int QuizCount { get; set; }
    public List<SubjectOverviewItem> Subjects { get; set; } = new();
}

public class SubjectsPageViewModel
{
    public List<SubjectOverviewItem> Subjects { get; set; } = new();
}
