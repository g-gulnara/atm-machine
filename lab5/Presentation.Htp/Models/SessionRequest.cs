using System.ComponentModel.DataAnnotations;

namespace Presentation.Htp.Models;

public class SessionRequest
{
    [Required]
    public Guid SessionId { get; set; }
}