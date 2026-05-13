using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using TeljoyTransactionPipeline.Functions.Interfaces;
using TeljoyTransactionPipeline.Functions.Models;
using TeljoyTransactionPipeline.Functions.Services;

namespace TeljoyTransactionPipeline.Tests;

public class TransactionProcessorTests
{
    [Fact]
    public async Task ProcessAsync_ShouldConvertAmountToZar_AndReturnEnrichedTransaction()
    {
        // Arrange
        var converterMock = new Mock<ICurrencyConverter>();

        converterMock
            .Setup(x => x.ConvertToZarAsync(100m, "USD", It.IsAny<CancellationToken>()))
            .ReturnsAsync(1850m);

        var loggerMock = new Mock<ILogger<TransactionProcessor>>();

        var processor = new TransactionProcessor(
            converterMock.Object,
            loggerMock.Object);

        var transaction = new TransactionRequest
        {
            TransactionId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            Amount = 100m,
            Currency = "USD",
            MerchantId = "MERCHANT-001",
            Timestamp = DateTime.Parse("2026-05-13T10:00:00Z").ToUniversalTime()
        };

        // Act
        var result = await processor.ProcessAsync(transaction, CancellationToken.None);

        // Assert
        result.RowKey.Should().Be(transaction.TransactionId.ToString());
        result.PartitionKey.Should().Be("MERCHANT-001");
        result.OriginalAmount.Should().Be(100m);
        result.OriginalCurrency.Should().Be("USD");
        result.ConvertedAmountZar.Should().Be(1850m);
        result.MerchantId.Should().Be("MERCHANT-001");
    }

    [Fact]
    public async Task CurrencyConverter_ShouldConvertUsdToZar()
    {
        // Arrange
        var converter = new CurrencyConverter();

        // Act
        var result = await converter.ConvertToZarAsync(
            100m,
            "USD",
            CancellationToken.None);

        // Assert
        result.Should().Be(1850m);
    }

    [Fact]
    public async Task CurrencyConverter_ShouldThrowException_ForUnsupportedCurrency()
    {
        // Arrange
        var converter = new CurrencyConverter();

        // Act
        var action = async () => await converter.ConvertToZarAsync(
            100m,
            "AUD",
            CancellationToken.None);

        // Assert
        await action.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Unsupported currency: AUD");
    }
}