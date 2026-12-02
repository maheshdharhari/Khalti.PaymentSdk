using System.Net;
using FluentAssertions;
using Khalti.PaymentSdk.Configuration;
using Khalti.PaymentSdk.Exceptions;
using Khalti.PaymentSdk.Http;
using Khalti.PaymentSdk.Legacy.Clients;
using Khalti.PaymentSdk.Legacy.Compatibility;
using Khalti.PaymentSdk.Legacy.Models;
using Khalti.PaymentSdk.Models.Banks;
using Khalti.PaymentSdk.Models.Common;
using Khalti.PaymentSdk.Models.Initiate;
using Khalti.PaymentSdk.Models.Refund;
using Microsoft.Extensions.Options;
using Xunit;

namespace Khalti.PaymentSdk.ContractTests;

public class ComprehensiveWireContractTests
{
    private const string SecretKey = "test_secret_key_comprehensive";

    [Theory]
    [InlineData(HttpStatusCode.InternalServerError)]
    [InlineData(HttpStatusCode.BadGateway)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    [InlineData(HttpStatusCode.GatewayTimeout)]
    public async Task Client_ShouldThrowKhaltiApiException_OnServerErrors(HttpStatusCode statusCode)
    {
        var handler = TestHttpMessageHandler.ReturningJson("{\"detail\": \"Khalti server error\"}", statusCode);
        var client = CreatePaymentClient(handler);

        var act = () => client.LookupPaymentAsync("PIDX_SERVER_ERR");

        var ex = (await act.Should().ThrowAsync<KhaltiApiException>()).Which;
        ex.StatusCode.Should().Be(statusCode);
        ex.Message.Should().Contain("Khalti server error");
    }

    [Fact]
    public async Task Client_ShouldThrowKhaltiAuthenticationException_On403Forbidden()
    {
        var handler = TestHttpMessageHandler.ReturningJson("{\"detail\": \"Merchant account suspended.\"}", HttpStatusCode.Forbidden);
        var client = CreatePaymentClient(handler);

        var act = () => client.LookupPaymentAsync("PIDX_FORBIDDEN");

        var ex = (await act.Should().ThrowAsync<KhaltiAuthenticationException>()).Which;
        ex.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task InitiatePaymentAsync_ShouldThrow_WhenResponseIsEmptyOrMissingPidx()
    {
        var handler = TestHttpMessageHandler.ReturningJson("{}");
        var client = CreatePaymentClient(handler);

        var request = new KhaltiInitiatePaymentRequest
        {
            ReturnUrl = "https://example.com/return",
            WebsiteUrl = "https://example.com",
            AmountInPaisa = 1000,
            PurchaseOrderId = "ORD-1",
            PurchaseOrderName = "Order"
        };

        var act = () => client.InitiatePaymentAsync(request);

        await act.Should().ThrowAsync<KhaltiApiException>()
            .WithMessage("*invalid or empty payment initiation response*");
    }

    [Fact]
    public async Task LookupPaymentAsync_ShouldThrow_WhenResponseIsEmptyOrMissingPidx()
    {
        var handler = TestHttpMessageHandler.ReturningJson("{}");
        var client = CreatePaymentClient(handler);

        var act = () => client.LookupPaymentAsync("PIDX_EMPTY");

        await act.Should().ThrowAsync<KhaltiApiException>()
            .WithMessage("*invalid lookup response*");
    }

    [Fact]
    public async Task RefundPaymentAsync_ShouldThrowKhaltiApiException_WhenRefundNotAllowed()
    {
        var errorJson = """{"detail": "Transaction cannot be refunded because 30 days have elapsed."}""";
        var handler = TestHttpMessageHandler.ReturningJson(errorJson, HttpStatusCode.BadRequest);
        var client = CreatePaymentClient(handler);

        var act = () => client.RefundPaymentAsync(new KhaltiRefundRequest
        {
            TransactionId = "TXN_NON_REFUNDABLE",
            AmountInPaisa = 1000
        });

        var ex = (await act.Should().ThrowAsync<KhaltiApiException>()).Which;
        ex.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        ex.Message.Should().Contain("Transaction cannot be refunded");
    }

    [Fact]
    public async Task GetBanksAsync_ShouldSendMobileCheckoutParam_WhenRequested()
    {
        var json = """{"total_pages": 1, "total_records": 0, "records": []}""";
        var handler = TestHttpMessageHandler.ReturningJson(json);
        var client = CreatePaymentClient(handler);

        var response = await client.GetBanksAsync(KhaltiPaymentType.MobileCheckout);

        handler.LastRequest!.RequestUri!.ToString().Should().Be("https://dev.khalti.com/api/v5/bank/?payment_type=mobilecheckout");
        response.Records.Should().BeEmpty();
    }

    [Fact]
    public async Task LegacyClient_ShouldThrowKhaltiApiException_WhenTokenInvalid()
    {
        var errorJson = """
        {
            "token": ["Invalid transaction token or expired."]
        }
        """;
        var handler = TestHttpMessageHandler.ReturningJson(errorJson, HttpStatusCode.BadRequest);
        var legacyClient = CreateLegacyClient(handler);

        var act = () => legacyClient.VerifyTokenAsync(new KhaltiLegacyVerifyRequest
        {
            Token = "INVALID_TOKEN",
            AmountInPaisa = 1000
        });

        var ex = (await act.Should().ThrowAsync<KhaltiApiException>()).Which;
        ex.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        ex.FieldErrors.Should().ContainKey("token");
    }

    [Fact]
    public async Task LegacyClient_ShouldMapRefundedStateCorrectly()
    {
        var legacyJson = """
        {
            "idx": "8xmeJnNXfoVjCvGcZiiGe7",
            "amount": 1000,
            "fee_amount": 30,
            "refunded": true,
            "state": { "idx": "DhvMj9hdRufLqkP8ZY4d8g", "name": "Refunded" }
        }
        """;
        var handler = TestHttpMessageHandler.ReturningJson(legacyJson);
        var legacyClient = CreateLegacyClient(handler);

        var res = await legacyClient.VerifyTokenAsync(new KhaltiLegacyVerifyRequest
        {
            Token = "QUao9cqFzxPgvWJNi9aKac",
            AmountInPaisa = 1000
        });

        res.Refunded.Should().BeTrue();
        res.ToModernStatus().Should().Be(KhaltiPaymentStatus.Refunded);
    }

    private static KhaltiPaymentClient CreatePaymentClient(TestHttpMessageHandler handler)
    {
        var options = Options.Create(new KhaltiOptions { Environment = KhaltiEnvironment.Sandbox, SecretKey = SecretKey });
        var authHandler = new KhaltiAuthHandler(options) { InnerHandler = handler };
        var httpClient = new HttpClient(authHandler) { BaseAddress = options.Value.GetBaseUri() };
        return new KhaltiPaymentClient(httpClient, options);
    }

    private static KhaltiLegacyClient CreateLegacyClient(TestHttpMessageHandler handler)
    {
        var options = Options.Create(new KhaltiOptions { Environment = KhaltiEnvironment.Sandbox, SecretKey = SecretKey });
        var authHandler = new KhaltiAuthHandler(options) { InnerHandler = handler };
        var httpClient = new HttpClient(authHandler) { BaseAddress = options.Value.GetBaseUri() };
        return new KhaltiLegacyClient(httpClient, options);
    }
}

