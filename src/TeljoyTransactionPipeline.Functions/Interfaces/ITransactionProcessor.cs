using TeljoyTransactionPipeline.Functions.Models;

namespace TeljoyTransactionPipeline.Functions.Interfaces;

public interface ITransactionProcessor
{
    Task<EnrichedTransaction> ProcessAsync(TransactionRequest transaction, CancellationToken cancellationToken);
}
