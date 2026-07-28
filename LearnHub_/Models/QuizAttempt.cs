namespace LearnHub.Models;

public class QuizAttempt
{
    public int AttemptID { get; set; }
    public int UserID { get; set; }
    public int QuizID { get; set; }
    public int Score { get; set; }
    public DateTime DateTaken { get; set; }

    public User? User { get; set; }
    public Quiz? Quiz { get; set; }
}
