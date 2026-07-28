using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;

namespace LearnHub.Services;

public class SmtpEmailService : IEmailService
{
    private readonly EmailSettings _settings;
    private readonly ILogger<SmtpEmailService> _logger;

    public SmtpEmailService(IOptions<EmailSettings> settings, ILogger<SmtpEmailService> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<bool> SendVerificationCodeAsync(string toEmail, string fullName, string code)
    {
        if (!_settings.IsConfigured)
        {
            _logger.LogInformation("Email SMTP is not configured. Verification code for {Email}: {Code}", toEmail, code);
            return false;
        }

        using var message = new MailMessage
        {
            From = new MailAddress(_settings.SenderEmail, _settings.SenderName),
            Subject = "LearnHub email verification code",
            Body = $"""
Hello {fullName},

Your LearnHub verification code is: {code}

This code will expire in 15 minutes.
""",
            IsBodyHtml = false
        };
        message.To.Add(toEmail);

        using var client = new SmtpClient(_settings.SmtpHost, _settings.SmtpPort)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(_settings.SenderEmail, _settings.SenderPassword)
        };

        await client.SendMailAsync(message);
        return true;
    }
}
