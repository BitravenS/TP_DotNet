using Microsoft.AspNetCore.Identity.UI.Services;
namespace SecureCore.Services;
public class EmailSender : IEmailSender
{
    private readonly ILogger<EmailSender> _logger;
    public EmailSender(ILogger<EmailSender> logger)
    {
        _logger = logger;
    }
    public Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        _logger.LogInformation($"""
            ========== EMAIL SENT ==========
            To: {email}
            Subject: {subject}
            {htmlMessage}
            ================================
            """);
        return Task.CompletedTask;
    }
}
