using System.ComponentModel.DataAnnotations;

namespace Presentation.Htp.Models;

public class DepositRequest
{
    [Required]
    public Guid SessionId { get; set; }

    [Range(1, double.MaxValue)]
    public decimal Amount { get; set; }
}