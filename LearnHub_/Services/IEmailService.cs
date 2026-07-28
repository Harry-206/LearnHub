namespace LearnHub.Services;

public interface IEmailService
{
    Task<bool> SendVerificationCodeAsync(string toEmail, string fullName, string code);
}
