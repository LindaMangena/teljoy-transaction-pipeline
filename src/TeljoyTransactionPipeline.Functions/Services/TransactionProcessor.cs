using Microsoft.Extensions.Logging;
using TeljoyTransactionPipeline.Functions.Interfaces;
using TeljoyTransactionPipeline.Functions.Models;

namespace TeljoyTransactionPipeline.Functions.Services;

public class TransactionProcessor : ITransactionProcessor
{
    private readonly ICurrencyConverter _currencyConverter;
    private readonly ILogger<TransactionProcessor> _logger;

    public TransactionProcessor(
        ICurrencyConverter currencyConverter,
        ILogger<TransactionProcessor> logger)
    {
        _currencyConverter = currencyConverter;
        _logger = logger;
    }

    public async Task<EnrichedTransaction> ProcessAsync(
        TransactionRequest transaction,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        _logger.LogInformation(
            "Processing transaction {TransactionId} for merchant {MerchantId}",
            transaction.TransactionId,
            transaction.MerchantId);

        var zarAmount = await _currencyConverter.ConvertToZarAsync(
            transaction.Amount,
            transaction.Currency,
            cancellationToken);

        return new EnrichedTransaction
        {
            PartitionKey = transaction.MerchantId,
            RowKey = transaction.TransactionId.ToString(),
            OriginalAmount = transaction.Amount,
            OriginalCurrency = transaction.Currency.ToUpperInvariant(),
            ConvertedAmountZar = zarAmount,
            MerchantId = transaction.MerchantId,
            TransactionTimestamp = transaction.Timestamp
        };
    }
}
