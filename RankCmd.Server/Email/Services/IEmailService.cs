using RankCmd.Server.Email.Models;

namespace RankCmd.Server.Email.Services;

public interface IEmailService
{
    /// <summary>
    /// Delivers a contact-form message to the site owner.
    /// </summary>
    Task SendContactMessageAsync(EmailModel email, CancellationToken cancellationToken = default);
}
