using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace Presentation.Htp.Models;

public class CreateUserSessionRequest
{
    [Required]
    public long AccountId { get; set; }

    [Required]
    [NotNull]
    [MinLength(4)]
    public string? Password { get; set; }
}