using System.ComponentModel.DataAnnotations;

namespace LearnHub.Models;

public class User
{
    public int UserID { get; set; }

    [MaxLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [MaxLength(50)]
    public string LastName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(255)]
    public string PasswordHash { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Role { get; set; } = "Learner";

    [MaxLength(20)]
    public string? PhoneNumber { get; set; }

    [MaxLength(30)]
    public string? GradeLevel { get; set; }

    public string? Bio { get; set; }

    public bool IsEmailConfirmed { get; set; }

    [MaxLength(10)]
    public string? EmailVerificationCode { get; set; }

    public DateTime? EmailVerificationExpiry { get; set; }

    public ICollection<QuizAttempt> QuizAttempts { get; set; } = new List<QuizAttempt>();
    public ICollection<Progress> ProgressRecords { get; set; } = new List<Progress>();
}
