using TeljoyTransactionPipeline.Functions.Models;

namespace TeljoyTransactionPipeline.Functions.Interfaces;

public interface ITransactionStorageService
{
    Task SaveAsync(EnrichedTransaction transaction, CancellationToken cancellationToken);
}
