using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using TeljoyTransactionPipeline.Functions.Interfaces;
using TeljoyTransactionPipeline.Functions.Models;

namespace TeljoyTransactionPipeline.Functions.Functions;

public class ProcessTransactionFunction
{
    private readonly ITransactionProcessor _transactionProcessor;
    private readonly ITransactionStorageService _storageService;
    private readonly ILogger<ProcessTransactionFunction> _logger;

    public ProcessTransactionFunction(
        ITransactionProcessor transactionProcessor,
        ITransactionStorageService storageService,
        ILogger<ProcessTransactionFunction> logger)
    {
        _transactionProcessor = transactionProcessor;
        _storageService = storageService;
        _logger = logger;
    }

    [Function("ProcessTransaction")]
    public async Task Run(
        [QueueTrigger("transactions", Connection = "AzureWebJobsStorage")] string message,
        CancellationToken cancellationToken)
    {
        var transaction = JsonSerializer.Deserialize<TransactionRequest>(
            message,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (transaction is null)
        {
            _logger.LogError("Invalid queue message received.");
            throw new InvalidOperationException("Invalid queue message.");
        }

        _logger.LogInformation(
            "Dequeued transaction {TransactionId} for merchant {MerchantId}",
            transaction.TransactionId,
            transaction.MerchantId);

        var enrichedTransaction = await _transactionProcessor.ProcessAsync(
            transaction,
            cancellationToken);

        await _storageService.SaveAsync(
            enrichedTransaction,
            cancellationToken);

        _logger.LogInformation(
            "Transaction {TransactionId} processed and saved successfully.",
            transaction.TransactionId);
    }
}