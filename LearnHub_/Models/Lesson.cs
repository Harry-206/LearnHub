using System.ComponentModel.DataAnnotations;

namespace LearnHub.Models;

public class Lesson
{
    public int LessonID { get; set; }
    public int SubjectID { get; set; }
    public int ChapterNumber { get; set; }

    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    public string ContentText { get; set; } = string.Empty;

    [MaxLength(255)]
    public string? MediaURL { get; set; }

    public Subject? Subject { get; set; }
    public ICollection<Quiz> Quizzes { get; set; } = new List<Quiz>();
}
