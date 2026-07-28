using System.ComponentModel.DataAnnotations;

namespace LearnHub.Models;

public class Quiz
{
    public int QuizID { get; set; }
    public int LessonID { get; set; }

    [MaxLength(150)]
    public string QuizTitle { get; set; } = string.Empty;

    public Lesson? Lesson { get; set; }
    public ICollection<Question> Questions { get; set; } = new List<Question>();
    public ICollection<QuizAttempt> QuizAttempts { get; set; } = new List<QuizAttempt>();
}
