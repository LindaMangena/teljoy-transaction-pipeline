using TeljoyTransactionPipeline.Functions.Interfaces;

namespace TeljoyTransactionPipeline.Functions.Services;

public class CurrencyConverter : ICurrencyConverter
{
    public Task<decimal> ConvertToZarAsync(decimal amount, string currency, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var rate = currency.ToUpperInvariant() switch
        {
            "USD" => 18.50m,
            "EUR" => 20.00m,
            "GBP" => 23.00m,
            "ZAR" => 1m,
            _ => throw new InvalidOperationException($"Unsupported currency: {currency}")
        };

        return Task.FromResult(decimal.Round(amount * rate, 2));
    }
}
