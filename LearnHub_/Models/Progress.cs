namespace LearnHub.Models;

public class Progress
{
    public int ProgressID { get; set; }
    public int UserID { get; set; }
    public int SubjectID { get; set; }
    public int CompletionPercentage { get; set; }
    public DateTime LatestAccessedDate { get; set; }

    public User? User { get; set; }
    public Subject? Subject { get; set; }
}
