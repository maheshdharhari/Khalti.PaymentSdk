using System.Net;
using FluentAssertions;
using Khalti.PaymentSdk.Configuration;
using Khalti.PaymentSdk.Http;
using Khalti.PaymentSdk.Models.Common;
using Microsoft.Extensions.Options;
using Xunit;

namespace Khalti.PaymentSdk.Tests;

public class KhaltiRecoveryTests
{
    private const string SecretKey = "test_secret_key_778899aabbcc";

    [Fact]
    public async Task RecoverTransactionAsync_ShouldGuideToFulfill_WhenPaymentIsCompleted()
    {
        var lookupJson = """
        {
            "pidx": "PIDX_REC_COMPLETED",
            "total_amount": 5000,
            "status": "Completed",
            "transaction_id": "TXN_REC_1",
            "fee": 0,
            "refunded": false
        }
        """;

        var client = CreateClientWithResponse(lookupJson);

        var recovery = await client.RecoverTransactionAsync("PIDX_REC_COMPLETED", 5000);

        recovery.IsPaid.Should().BeTrue();
        recovery.CanRetrySafely.Should().BeFalse();
        recovery.IsAmbiguous.Should().BeFalse();
        recovery.TransactionId.Should().Be("TXN_REC_1");
        recovery.ActionRecommendation.Should().Contain("Safe to fulfill order");
    }

    [Fact]
    public async Task RecoverTransactionAsync_ShouldWarnNotToDuplicate_WhenPaymentIsPending()
    {
        var lookupJson = """
        {
            "pidx": "PIDX_REC_PENDING",
            "total_amount": 5000,
            "status": "Pending",
            "transaction_id": null,
            "fee": 0,
            "refunded": false
        }
        """;

        var client = CreateClientWithResponse(lookupJson);

        var recovery = await client.RecoverTransactionAsync("PIDX_REC_PENDING", 5000);

        recovery.IsPaid.Should().BeFalse();
        recovery.CanRetrySafely.Should().BeFalse();
        recovery.IsAmbiguous.Should().BeTrue();
        recovery.Status.Should().Be(KhaltiPaymentStatus.Pending);
        recovery.ActionRecommendation.Should().Contain("Do NOT initiate a duplicate payment");
    }

    [Fact]
    public async Task RecoverTransactionAsync_ShouldAllowRetry_WhenSessionExpiredOrNotFound()
    {
        var lookupJson = """
        {
            "pidx": "PIDX_REC_EXPIRED",
            "total_amount": 5000,
            "status": "Expired",
            "transaction_id": null,
            "fee": 0,
            "refunded": false
        }
        """;

        var client = CreateClientWithResponse(lookupJson);

        var recovery = await client.RecoverTransactionAsync("PIDX_REC_EXPIRED", 5000);

        recovery.IsPaid.Should().BeFalse();
        recovery.CanRetrySafely.Should().BeTrue();
        recovery.IsAmbiguous.Should().BeFalse();
        recovery.Status.Should().Be(KhaltiPaymentStatus.Expired);
        recovery.ActionRecommendation.Should().Contain("Safe to initiate a new payment session");
    }

    private static KhaltiPaymentClient CreateClientWithResponse(string json, HttpStatusCode statusCode = HttpStatusCode.OK)
    {
        var handler = new SimpleTestHandler(_ => new HttpResponseMessage(statusCode)
        {
            Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json")
        });

        var options = Options.Create(new KhaltiOptions { Environment = KhaltiEnvironment.Sandbox, SecretKey = SecretKey });
        var authHandler = new KhaltiAuthHandler(options) { InnerHandler = handler };
        var httpClient = new HttpClient(authHandler) { BaseAddress = options.Value.GetBaseUri() };
        return new KhaltiPaymentClient(httpClient, options);
    }

    private sealed class SimpleTestHandler(Func<HttpRequestMessage, HttpResponseMessage> func) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => Task.FromResult(func(request));
    }
}

