using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace Presentation.Htp.Models;

public sealed class CreateAdminSessionRequest
{
    [Required]
    [NotNull]
    [MinLength(4)]
    public string? SystemPassword { get; set; }
}