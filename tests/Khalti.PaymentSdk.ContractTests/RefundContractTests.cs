using System.Net;
using FluentAssertions;
using Khalti.PaymentSdk.Configuration;
using Khalti.PaymentSdk.Http;
using Khalti.PaymentSdk.Models.Refund;
using Microsoft.Extensions.Options;
using Xunit;

namespace Khalti.PaymentSdk.ContractTests;

public class RefundContractTests
{
    private const string SecretKey = "test_secret_key_778899aabbcc";

    [Fact]
    public async Task RefundPaymentAsync_ShouldProcessWalletFullRefund()
    {
        var refundResponseJson = """{ "detail": "Transaction refund successful." }""";

        var handler = TestHttpMessageHandler.ReturningJson(refundResponseJson);
        var options = Options.Create(new KhaltiOptions { Environment = KhaltiEnvironment.Sandbox, SecretKey = SecretKey });
        var authHandler = new KhaltiAuthHandler(options) { InnerHandler = handler };
        var httpClient = new HttpClient(authHandler) { BaseAddress = options.Value.GetBaseUri() };
        var client = new KhaltiPaymentClient(httpClient, options);

        var response = await client.RefundPaymentAsync(new KhaltiRefundRequest
        {
            TransactionId = "TXN_WALLET_1"
        });

        handler.LastRequest!.Method.Should().Be(HttpMethod.Post);
        handler.LastRequest.RequestUri!.ToString().Should().Be("https://dev.khalti.com/api/merchant-transaction/TXN_WALLET_1/refund/");
        response.IsSuccess.Should().BeTrue();
        response.Detail.Should().Be("Transaction refund successful.");
    }

    [Fact]
    public async Task RefundPaymentAsync_ShouldProcessBankPartialRefund()
    {
        var refundResponseJson = """{ "detail": "Transaction refund successful." }""";

        var handler = TestHttpMessageHandler.ReturningJson(refundResponseJson);
        var options = Options.Create(new KhaltiOptions { Environment = KhaltiEnvironment.Sandbox, SecretKey = SecretKey });
        var authHandler = new KhaltiAuthHandler(options) { InnerHandler = handler };
        var httpClient = new HttpClient(authHandler) { BaseAddress = options.Value.GetBaseUri() };
        var client = new KhaltiPaymentClient(httpClient, options);

        var response = await client.RefundPaymentAsync(new KhaltiRefundRequest
        {
            TransactionId = "TXN_BANK_1",
            AmountInPaisa = 5000,
            Mobile = "9800000001"
        });

        handler.LastRequest!.Method.Should().Be(HttpMethod.Post);
        handler.LastRequest.RequestUri!.ToString().Should().Be("https://dev.khalti.com/api/merchant-transaction/TXN_BANK_1/refund/");
        handler.LastRequestBody.Should().Contain("\"amount\":5000");
        handler.LastRequestBody.Should().Contain("\"mobile\":\"9800000001\"");

        response.IsSuccess.Should().BeTrue();
    }
}
