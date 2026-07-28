using System.ComponentModel.DataAnnotations;

namespace LearnHub.Models;

public class Subject
{
    public int SubjectID { get; set; }

    [MaxLength(100)]
    public string SubjectName { get; set; } = string.Empty;

    public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
    public ICollection<Progress> ProgressRecords { get; set; } = new List<Progress>();
}
