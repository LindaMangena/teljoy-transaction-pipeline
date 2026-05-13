using System.ComponentModel.DataAnnotations;

namespace TeljoyTransactionPipeline.Functions.Models;

public class TransactionRequest
{
    [Required]
    public Guid TransactionId { get; set; }

    [Range(0.01, double.MaxValue)]
    public decimal Amount { get; set; }

    [Required]
    [StringLength(3, MinimumLength = 3)]
    public string Currency { get; set; } = string.Empty;

    [Required]
    public string MerchantId { get; set; } = string.Empty;

    public DateTime Timestamp { get; set; }
}
