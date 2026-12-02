using System.Net;
using FluentAssertions;
using Khalti.PaymentSdk.Configuration;
using Khalti.PaymentSdk.Exceptions;
using Khalti.PaymentSdk.Http;
using Microsoft.Extensions.Options;
using Xunit;

namespace Khalti.PaymentSdk.ContractTests;

public class ErrorHandlingContractTests
{
    private const string SecretKey = "test_secret_key_778899aabbcc";

    [Fact]
    public async Task Client_ShouldThrowKhaltiAuthenticationException_On401()
    {
        var errorJson = """{"detail": "Invalid secret key provided."}""";
        var handler = TestHttpMessageHandler.ReturningJson(errorJson, HttpStatusCode.Unauthorized);

        var options = Options.Create(new KhaltiOptions { Environment = KhaltiEnvironment.Sandbox, SecretKey = SecretKey });
        var authHandler = new KhaltiAuthHandler(options) { InnerHandler = handler };
        var httpClient = new HttpClient(authHandler) { BaseAddress = options.Value.GetBaseUri() };
        var client = new KhaltiPaymentClient(httpClient, options);

        var act = () => client.LookupPaymentAsync("PIDX_UNAUTH");

        var ex = (await act.Should().ThrowAsync<KhaltiAuthenticationException>()).Which;
        ex.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        ex.Message.Should().Contain("Invalid secret key provided.");
    }

    [Fact]
    public async Task Client_ShouldThrowKhaltiTransactionNotFoundException_On404()
    {
        var errorJson = """{"detail": "Transaction not found."}""";
        var handler = TestHttpMessageHandler.ReturningJson(errorJson, HttpStatusCode.NotFound);

        var options = Options.Create(new KhaltiOptions { Environment = KhaltiEnvironment.Sandbox, SecretKey = SecretKey });
        var authHandler = new KhaltiAuthHandler(options) { InnerHandler = handler };
        var httpClient = new HttpClient(authHandler) { BaseAddress = options.Value.GetBaseUri() };
        var client = new KhaltiPaymentClient(httpClient, options);

        var act = () => client.LookupPaymentAsync("PIDX_NONEXISTENT");

        var ex = (await act.Should().ThrowAsync<KhaltiTransactionNotFoundException>()).Which;
        ex.StatusCode.Should().Be(HttpStatusCode.NotFound);
        ex.Identifier.Should().Be("PIDX_NONEXISTENT");
    }

    [Fact]
    public async Task Client_ShouldThrowKhaltiApiException_WithFieldErrors_On400()
    {
        var errorJson = """
        {
            "amount": ["Amount must be greater than 1000 paisa."]
        }
        """;
        var handler = TestHttpMessageHandler.ReturningJson(errorJson, HttpStatusCode.BadRequest);

        var options = Options.Create(new KhaltiOptions { Environment = KhaltiEnvironment.Sandbox, SecretKey = SecretKey });
        var authHandler = new KhaltiAuthHandler(options) { InnerHandler = handler };
        var httpClient = new HttpClient(authHandler) { BaseAddress = options.Value.GetBaseUri() };
        var client = new KhaltiPaymentClient(httpClient, options);

        var act = () => client.LookupPaymentAsync("PIDX_BAD");

        var ex = (await act.Should().ThrowAsync<KhaltiApiException>()).Which;
        ex.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        ex.FieldErrors.Should().ContainKey("amount");
    }

    [Fact]
    public async Task Client_ShouldThrowKhaltiNetworkException_OnTransportFailure()
    {
        var handler = new TestHttpMessageHandler(_ => throw new HttpRequestException("DNS resolution failure"));

        var options = Options.Create(new KhaltiOptions { Environment = KhaltiEnvironment.Sandbox, SecretKey = SecretKey });
        var authHandler = new KhaltiAuthHandler(options) { InnerHandler = handler };
        var httpClient = new HttpClient(authHandler) { BaseAddress = options.Value.GetBaseUri() };
        var client = new KhaltiPaymentClient(httpClient, options);

        var act = () => client.LookupPaymentAsync("PIDX_NET_ERR");

        var ex = (await act.Should().ThrowAsync<KhaltiNetworkException>()).Which;
        ex.Message.Should().Contain("Network failure communicating with Khalti");
    }
}
