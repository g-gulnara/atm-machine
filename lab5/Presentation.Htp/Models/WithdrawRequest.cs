using System.ComponentModel.DataAnnotations;

namespace Presentation.Htp.Models;

public class WithdrawRequest
{
    [Required]
    public Guid SessionId { get; set; }

    [Required]
    [Range(1, double.MaxValue)]
    public decimal Amount { get; set; }
}