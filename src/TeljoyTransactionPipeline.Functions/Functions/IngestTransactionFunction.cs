using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Text.Json;
using Azure.Storage.Queues;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using TeljoyTransactionPipeline.Functions.Models;

namespace TeljoyTransactionPipeline.Functions.Functions;

public class IngestTransactionFunction
{
    private const string QueueName = "transactions";

    private readonly IConfiguration _configuration;
    private readonly ILogger<IngestTransactionFunction> _logger;

    public IngestTransactionFunction(
        IConfiguration configuration,
        ILogger<IngestTransactionFunction> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    [Function("IngestTransaction")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Function, "post", Route = "IngestTransaction")] HttpRequestData req,
        CancellationToken cancellationToken)
    {
        var body = await new StreamReader(req.Body).ReadToEndAsync(cancellationToken);

        var transaction = JsonSerializer.Deserialize<TransactionRequest>(
            body,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        if (transaction is null)
        {
            return await CreateBadRequest(req, "Invalid request body.", cancellationToken);
        }

        var validationResults = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(
            transaction,
            new ValidationContext(transaction),
            validationResults,
            true);

        if (!isValid)
        {
            var errors = validationResults
                .Select(x => x.ErrorMessage)
                .ToList();

            return await CreateBadRequest(req, errors, cancellationToken);
        }

        var connectionString = _configuration["AzureWebJobsStorage"]
            ?? throw new InvalidOperationException("AzureWebJobsStorage missing.");

        var queueClient = new QueueClient(connectionString, QueueName);

        await queueClient.CreateIfNotExistsAsync(cancellationToken: cancellationToken);

        var queueMessage = JsonSerializer.Serialize(transaction);

        await queueClient.SendMessageAsync(
            queueMessage,
            cancellationToken);

        _logger.LogInformation(
            "Transaction {TransactionId} queued successfully.",
            transaction.TransactionId);

        var response = req.CreateResponse(HttpStatusCode.Accepted);

        await response.WriteAsJsonAsync(new
        {
            message = "Transaction queued successfully.",
            transactionId = transaction.TransactionId
        }, cancellationToken);

        return response;
    }

    private static async Task<HttpResponseData> CreateBadRequest(
        HttpRequestData req,
        object errors,
        CancellationToken cancellationToken)
    {
        var response = req.CreateResponse(HttpStatusCode.BadRequest);

        await response.WriteAsJsonAsync(new
        {
            message = "Validation failed.",
            errors
        }, cancellationToken);

        return response;
    }
}