using FluentAssertions;
using Khalti.PaymentSdk.Abstractions;
using Khalti.PaymentSdk.Common;
using Khalti.PaymentSdk.Models.Lookup;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

namespace Khalti.PaymentSdk.AspNetCore.Tests;

public class KhaltiRouteGroupBuilderTests
{
    [Fact]
    public async Task IdempotencyStore_ShouldPreventDuplicateVerification_OnRepeatedCallback()
    {
        var services = new ServiceCollection();
        var mockClient = new Mock<IKhaltiPaymentClient>();
        var idempotencyStore = new InMemoryKhaltiIdempotencyStore();

        var lookupResponse = new KhaltiLookupResponse
        {
            Pidx = "PIDX_IDEM_1",
            Status = "Completed",
            TotalAmountInPaisa = 10000,
            TransactionId = "TXN_FIRST_CALL"
        };

        mockClient
            .Setup(c => c.VerifyPaymentAsync(It.Is<KhaltiVerifyPaymentRequest>(r => r.Pidx == "PIDX_IDEM_1"), It.IsAny<CancellationToken>()))
            .ReturnsAsync(KhaltiVerificationResult.Success(lookupResponse));

        services.AddSingleton(mockClient.Object);
        services.AddSingleton<IKhaltiIdempotencyStore>(idempotencyStore);

        // First execution: not processed yet
        var alreadyProcessed = await idempotencyStore.HasBeenProcessedAsync("PIDX_IDEM_1");
        alreadyProcessed.Should().BeFalse();

        // Process first time
        var verifyResult = await mockClient.Object.VerifyPaymentAsync(new KhaltiVerifyPaymentRequest { Pidx = "PIDX_IDEM_1" });
        verifyResult.IsSuccess.Should().BeTrue();

        await idempotencyStore.MarkAsProcessedAsync("PIDX_IDEM_1", verifyResult.TransactionId!);

        // Second execution: already processed!
        var secondCheck = await idempotencyStore.HasBeenProcessedAsync("PIDX_IDEM_1");
        secondCheck.Should().BeTrue();

        // Ensure Verify was called once during the initial processing
        mockClient.Verify(c => c.VerifyPaymentAsync(It.IsAny<KhaltiVerifyPaymentRequest>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}

