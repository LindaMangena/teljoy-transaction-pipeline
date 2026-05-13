namespace TeljoyTransactionPipeline.Functions.Interfaces;

public interface ICurrencyConverter
{
    Task<decimal> ConvertToZarAsync(decimal amount, string currency, CancellationToken cancellationToken);
}
