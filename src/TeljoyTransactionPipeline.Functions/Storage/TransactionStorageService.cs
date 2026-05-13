using Azure.Data.Tables;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using TeljoyTransactionPipeline.Functions.Interfaces;
using TeljoyTransactionPipeline.Functions.Models;

namespace TeljoyTransactionPipeline.Functions.Storage;

public class TransactionStorageService : ITransactionStorageService
{
    private readonly TableClient _tableClient;
    private readonly ILogger<TransactionStorageService> _logger;

    public TransactionStorageService(
        IConfiguration configuration,
        ILogger<TransactionStorageService> logger)
    {
        _logger = logger;

        var connectionString = configuration["AzureWebJobsStorage"]
            ?? throw new InvalidOperationException("AzureWebJobsStorage missing.");

        _tableClient = new TableClient(
            connectionString,
            "EnrichedTransactions");
    }

    public async Task SaveAsync(
        EnrichedTransaction transaction,
        CancellationToken cancellationToken)
    {
        try
        {
            await _tableClient.CreateIfNotExistsAsync(cancellationToken);

            await _tableClient.UpsertEntityAsync(
                transaction,
                TableUpdateMode.Replace,
                cancellationToken);

            _logger.LogInformation(
                "Saved transaction {TransactionId} to table storage.",
                transaction.RowKey);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed saving transaction {TransactionId}",
                transaction.RowKey);

            throw;
        }
    }
}