using System.ComponentModel.DataAnnotations;

namespace LearnHub.Models;

public class Question
{
    public int QuestionID { get; set; }
    public int QuizID { get; set; }
    public string QuestionText { get; set; } = string.Empty;

    [MaxLength(255)]
    public string OptionA { get; set; } = string.Empty;

    [MaxLength(255)]
    public string OptionB { get; set; } = string.Empty;

    [MaxLength(255)]
    public string OptionC { get; set; } = string.Empty;

    [MaxLength(255)]
    public string OptionD { get; set; } = string.Empty;

    [MaxLength(10)]
    public string CorrectAnswer { get; set; } = string.Empty;

    public Quiz? Quiz { get; set; }
}
