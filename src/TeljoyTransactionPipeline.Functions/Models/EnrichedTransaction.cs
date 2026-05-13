using Azure;
using Azure.Data.Tables;

namespace TeljoyTransactionPipeline.Functions.Models;

public class EnrichedTransaction : ITableEntity
{
    public string PartitionKey { get; set; } = string.Empty;

    public string RowKey { get; set; } = string.Empty;

    public decimal OriginalAmount { get; set; }

    public string OriginalCurrency { get; set; } = string.Empty;

    public decimal ConvertedAmountZar { get; set; }

    public string MerchantId { get; set; } = string.Empty;

    public DateTime TransactionTimestamp { get; set; }

    public DateTimeOffset? Timestamp { get; set; }

    public ETag ETag { get; set; }
}