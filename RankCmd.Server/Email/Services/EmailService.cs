using RankCmd.Server.Email.Models;

namespace RankCmd.Server.Email.Services;

public class EmailService(ILogger<EmailService> logger) : IEmailService
{
    public const string ContactRateLimitPolicy = "contact";

    public Task SendContactMessageAsync(EmailModel email, CancellationToken cancellationToken = default)
    {
        // TODO: Replace with a real provider (e.g. Mailgun). For now, just log the submission.
        logger.LogInformation(
            "Contact form submission from {Email}: {Message}",
            email.Email,
            email.Message);

        return Task.CompletedTask;
    }
}
