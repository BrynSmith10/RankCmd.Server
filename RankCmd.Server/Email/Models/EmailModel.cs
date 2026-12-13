using System.ComponentModel.DataAnnotations;

namespace RankCmd.Server.Email.Models;

/// <summary>
/// A message submitted through the website's contact form (feature requests, bug reports, etc.).
/// </summary>
public class EmailModel
{
    [Required]
    [EmailAddress]
    [MaxLength(254)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(5000)]
    public string Message { get; set; } = string.Empty;
}
