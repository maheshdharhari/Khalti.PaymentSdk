using System.Net;
using FluentAssertions;
using Khalti.PaymentSdk.Configuration;
using Khalti.PaymentSdk.Http;
using Khalti.PaymentSdk.Legacy.Clients;
using Khalti.PaymentSdk.Legacy.Compatibility;
using Khalti.PaymentSdk.Legacy.Models;
using Khalti.PaymentSdk.Models.Common;
using Microsoft.Extensions.Options;
using Xunit;

namespace Khalti.PaymentSdk.ContractTests;

public class LegacyVerifyContractTests
{
    private const string SecretKey = "test_secret_key_778899aabbcc";

    [Fact]
    public async Task VerifyTokenAsync_ShouldSendCorrectRequestAndParseResponse()
    {
        var legacyJson = """
        {
            "idx": "8xmeJnNXfoVjCvGcZiiGe7",
            "type": {
                "idx": "e476BL6jt9kgagEmsakyTL",
                "name": "Wallet payment"
            },
            "state": {
                "idx": "DhvMj9hdRufLqkP8ZY4d8g",
                "name": "Completed",
                "template": "is complete"
            },
            "amount": 1000,
            "fee_amount": 30,
            "refunded": false,
            "created_on": "2026-10-27T14:48:08.867125+05:45",
            "ebanker": null,
            "user": {
                "idx": "cCaPkRPQGn5D8StkiqqMJg",
                "name": "Test User",
                "mobile": "9800000001"
            },
            "merchant": {
                "idx": "UM75Gm2gWmZvA4TPwkwZye",
                "name": "Test Merchant",
                "mobile": "testmerchant@khalti.com"
            }
        }
        """;

        var handler = TestHttpMessageHandler.ReturningJson(legacyJson);
        var options = Options.Create(new KhaltiOptions { Environment = KhaltiEnvironment.Sandbox, SecretKey = SecretKey });
        var authHandler = new KhaltiAuthHandler(options) { InnerHandler = handler };
        var httpClient = new HttpClient(authHandler) { BaseAddress = options.Value.GetBaseUri() };
        var client = new KhaltiLegacyClient(httpClient, options);

        var response = await client.VerifyTokenAsync(new KhaltiLegacyVerifyRequest
        {
            Token = "QUao9cqFzxPgvWJNi9aKac",
            AmountInPaisa = 1000
        });

        handler.LastRequest!.Method.Should().Be(HttpMethod.Post);
        handler.LastRequest.RequestUri!.ToString().Should().Be("https://dev.khalti.com/api/v2/payment/verify/");
        handler.LastRequestBody.Should().Contain("\"token\":\"QUao9cqFzxPgvWJNi9aKac\"");
        handler.LastRequestBody.Should().Contain("\"amount\":1000");

        response.Idx.Should().Be("8xmeJnNXfoVjCvGcZiiGe7");
        response.AmountInPaisa.Should().Be(1000);
        response.IsCompleted.Should().BeTrue();
        response.ToModernStatus().Should().Be(KhaltiPaymentStatus.Completed);
        response.User!.Name.Should().Be("Test User");
    }
}
