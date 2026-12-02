using System.Net;
using FluentAssertions;
using Khalti.PaymentSdk.Configuration;
using Khalti.PaymentSdk.Http;
using Khalti.PaymentSdk.Models.Common;
using Khalti.PaymentSdk.Models.Lookup;
using Microsoft.Extensions.Options;
using Xunit;

namespace Khalti.PaymentSdk.ContractTests;

public class PaymentLookupAndVerificationContractTests
{
    private const string SecretKey = "test_secret_key_778899aabbcc";

    [Fact]
    public async Task LookupPaymentAsync_ShouldSendCorrectRequestAndParseResponse()
    {
        var lookupJson = """
        {
            "pidx": "H6Jkx9b4R8G4v6j5K2m1Q9",
            "total_amount": 10000,
            "status": "Completed",
            "transaction_id": "TXN_987654321",
            "fee": 0,
            "refunded": false
        }
        """;

        var handler = TestHttpMessageHandler.ReturningJson(lookupJson);
        var options = Options.Create(new KhaltiOptions { Environment = KhaltiEnvironment.Sandbox, SecretKey = SecretKey });
        var authHandler = new KhaltiAuthHandler(options) { InnerHandler = handler };
        var httpClient = new HttpClient(authHandler) { BaseAddress = options.Value.GetBaseUri() };
        var client = new KhaltiPaymentClient(httpClient, options);

        var response = await client.LookupPaymentAsync("H6Jkx9b4R8G4v6j5K2m1Q9");

        handler.LastRequest!.Method.Should().Be(HttpMethod.Post);
        handler.LastRequest.RequestUri!.ToString().Should().Be("https://dev.khalti.com/api/v2/epayment/lookup/");
        handler.LastRequestBody.Should().Contain("\"pidx\":\"H6Jkx9b4R8G4v6j5K2m1Q9\"");

        response.Pidx.Should().Be("H6Jkx9b4R8G4v6j5K2m1Q9");
        response.TotalAmountInPaisa.Should().Be(10000);
        response.Status.Should().Be("Completed");
        response.StatusEnum.Should().Be(KhaltiPaymentStatus.Completed);
        response.IsCompleted.Should().BeTrue();
        response.TransactionId.Should().Be("TXN_987654321");
    }

    [Fact]
    public async Task VerifyPaymentAsync_ShouldSucceed_WhenStatusIsCompletedAndAmountMatches()
    {
        var lookupJson = """
        {
            "pidx": "PIDX_VALID",
            "total_amount": 10000,
            "status": "Completed",
            "transaction_id": "TXN_SUCCESS_1",
            "fee": 0,
            "refunded": false
        }
        """;

        var handler = TestHttpMessageHandler.ReturningJson(lookupJson);
        var options = Options.Create(new KhaltiOptions { Environment = KhaltiEnvironment.Sandbox, SecretKey = SecretKey });
        var authHandler = new KhaltiAuthHandler(options) { InnerHandler = handler };
        var httpClient = new HttpClient(authHandler) { BaseAddress = options.Value.GetBaseUri() };
        var client = new KhaltiPaymentClient(httpClient, options);

        var result = await client.VerifyPaymentAsync(new KhaltiVerifyPaymentRequest
        {
            Pidx = "PIDX_VALID",
            ExpectedAmountInPaisa = 10000,
            ExpectedPurchaseOrderId = "ORDER-100"
        });

        result.IsSuccess.Should().BeTrue();
        result.Pidx.Should().Be("PIDX_VALID");
        result.TransactionId.Should().Be("TXN_SUCCESS_1");
        result.AmountMatches.Should().BeTrue();
        result.Status.Should().Be(KhaltiPaymentStatus.Completed);
    }

    [Fact]
    public async Task VerifyPaymentAsync_ShouldFail_WhenAmountMismatchDetected()
    {
        var lookupJson = """
        {
            "pidx": "PIDX_TAMPERED",
            "total_amount": 500,
            "status": "Completed",
            "transaction_id": "TXN_SUSPECT_1",
            "fee": 0,
            "refunded": false
        }
        """;

        var handler = TestHttpMessageHandler.ReturningJson(lookupJson);
        var options = Options.Create(new KhaltiOptions { Environment = KhaltiEnvironment.Sandbox, SecretKey = SecretKey });
        var authHandler = new KhaltiAuthHandler(options) { InnerHandler = handler };
        var httpClient = new HttpClient(authHandler) { BaseAddress = options.Value.GetBaseUri() };
        var client = new KhaltiPaymentClient(httpClient, options);

        var result = await client.VerifyPaymentAsync(new KhaltiVerifyPaymentRequest
        {
            Pidx = "PIDX_TAMPERED",
            ExpectedAmountInPaisa = 10000 // Expected 10000, but only 500 paid!
        });

        result.IsSuccess.Should().BeFalse();
        result.AmountMatches.Should().BeFalse();
        result.Message.Should().Contain("Payment amount mismatch");
    }

    [Fact]
    public async Task VerifyPaymentAsync_ShouldFail_WhenPaymentIsNotCompleted()
    {
        var lookupJson = """
        {
            "pidx": "PIDX_PENDING",
            "total_amount": 10000,
            "status": "Pending",
            "transaction_id": null,
            "fee": 0,
            "refunded": false
        }
        """;

        var handler = TestHttpMessageHandler.ReturningJson(lookupJson);
        var options = Options.Create(new KhaltiOptions { Environment = KhaltiEnvironment.Sandbox, SecretKey = SecretKey });
        var authHandler = new KhaltiAuthHandler(options) { InnerHandler = handler };
        var httpClient = new HttpClient(authHandler) { BaseAddress = options.Value.GetBaseUri() };
        var client = new KhaltiPaymentClient(httpClient, options);

        var result = await client.VerifyPaymentAsync(new KhaltiVerifyPaymentRequest
        {
            Pidx = "PIDX_PENDING",
            ExpectedAmountInPaisa = 10000
        });

        result.IsSuccess.Should().BeFalse();
        result.Status.Should().Be(KhaltiPaymentStatus.Pending);
        result.Message.Should().Contain("Payment is not completed");
    }
}
