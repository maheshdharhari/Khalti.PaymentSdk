using System.Net;
using FluentAssertions;
using Khalti.PaymentSdk.Exceptions;
using Xunit;

namespace Khalti.PaymentSdk.Tests;

public class KhaltiExceptionsHierarchyTests
{
    [Fact]
    public void KhaltiException_ShouldInheritFromException()
    {
        var ex = new KhaltiException("Base error", new InvalidOperationException("Inner"));
        ex.Message.Should().Be("Base error");
        ex.InnerException.Should().BeOfType<InvalidOperationException>();
    }

    [Fact]
    public void KhaltiValidationException_ShouldStoreValidationErrors()
    {
        var ex = new KhaltiValidationException("Validation failed", ["Error 1", "Error 2"]);
        ex.ValidationErrors.Should().HaveCount(2);
        ex.ValidationErrors.Should().Contain("Error 1");
    }

    [Fact]
    public void KhaltiAuthenticationException_ShouldStoreStatusCode()
    {
        var ex = new KhaltiAuthenticationException("Unauthorized key", HttpStatusCode.Forbidden);
        ex.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public void KhaltiApiException_ShouldRetainFieldErrorsAndBody()
    {
        var fieldErrors = new Dictionary<string, string[]>
        {
            ["amount"] = ["Amount must be greater than 10."]
        };

        var ex = new KhaltiApiException("Bad request", HttpStatusCode.BadRequest, "{ \"amount\": [\"...\"] }", fieldErrors);

        ex.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        ex.ResponseBody.Should().Contain("{ \"amount\"");
        ex.FieldErrors.Should().ContainKey("amount");
    }

    [Fact]
    public void KhaltiTransactionNotFoundException_ShouldRetainIdentifier()
    {
        var ex = new KhaltiTransactionNotFoundException("Txn not found", "PIDX_MISSING", "{\"detail\":\"not found\"}");

        ex.Identifier.Should().Be("PIDX_MISSING");
        ex.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public void KhaltiPaymentPendingException_ShouldRetainPidx()
    {
        var ex = new KhaltiPaymentPendingException("PIDX_PENDING_01", "Payment still pending");
        ex.Pidx.Should().Be("PIDX_PENDING_01");
    }

    [Fact]
    public void KhaltiNetworkAndTimeoutExceptions_ShouldRetainMessageAndInner()
    {
        var netEx = new KhaltiNetworkException("Connection reset", new HttpRequestException("Socket error"));
        var timeoutEx = new KhaltiTimeoutException("Gateway timed out", new TimeoutException());

        netEx.Message.Should().Contain("Connection reset");
        timeoutEx.Message.Should().Contain("Gateway timed out");
    }
}

