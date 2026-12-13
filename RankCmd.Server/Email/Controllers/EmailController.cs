using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using RankCmd.Server.Email.Models;
using RankCmd.Server.Email.Services;

namespace RankCmd.Server.Email.Controllers;

[ApiController]
[Route("v1/email")]
public class EmailController(IEmailService emailService) : ControllerBase
{
    // POST v1/email/contact
    // [ApiController] automatically returns 400 with validation details if the body is invalid.
    [HttpPost("contact")]
    [EnableRateLimiting(EmailService.ContactRateLimitPolicy)]
    public async Task<IActionResult> Contact([FromBody] EmailModel email, CancellationToken cancellationToken)
    {
        await emailService.SendContactMessageAsync(email, cancellationToken);
        return Accepted(new { message = "Thanks! Your message has been received." });
    }
}
