using System.ComponentModel.DataAnnotations;

namespace LearnHub.ViewModels;

public class RegisterViewModel
{
    [Required]
    [StringLength(101, MinimumLength = 2)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(6)]
    [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).{6,}$", ErrorMessage = "Password must be at least 6 characters and include letters and numbers.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Password and confirmation password do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class LoginViewModel
{
    [Required]
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}

public class ProfileViewModel
{
    [Required]
    [StringLength(101, MinimumLength = 2)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Phone Number")]
    [RegularExpression(@"^\+60[0-9\s-]{7,12}$", ErrorMessage = "Phone number must start with +60. Example: +60123456789.")]
    public string? PhoneNumber { get; set; }

    [Display(Name = "Grade Level")]
    [StringLength(30)]
    public string? GradeLevel { get; set; }

    [StringLength(1000)]
    public string? Bio { get; set; }

    [DataType(DataType.Password)]
    [RegularExpression(@"^$|^(?=.*[A-Za-z])(?=.*\d).{6,}$", ErrorMessage = "New password must be at least 6 characters and include letters and numbers.")]
    [Display(Name = "New Password")]
    public string? Password { get; set; }
}

public class VerifyEmailViewModel
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(6, MinimumLength = 6)]
    [RegularExpression(@"^[0-9]{6}$", ErrorMessage = "Verification code must be 6 digits.")]
    [Display(Name = "Verification Code")]
    public string Code { get; set; } = string.Empty;
}
