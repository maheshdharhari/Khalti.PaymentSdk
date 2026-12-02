using System.Net;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Xunit;

namespace Khalti.PaymentSdk.AspNetCore.Tests;

public class KhaltiPaymentRedirectResultTests
{
    [Fact]
    public async Task ExecuteAsync_ShouldSet303StatusCode_AndWriteHtmlRedirect()
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();

        var paymentUrl = "https://pay.khalti.com/?pidx=PIDX_TEST_123";
        var result = new KhaltiPaymentRedirectResult(paymentUrl, "PIDX_TEST_123");

        await result.ExecuteAsync(context);

        context.Response.StatusCode.Should().Be((int)HttpStatusCode.RedirectMethod);
        context.Response.Headers.Location.ToString().Should().Be(paymentUrl);
        context.Response.ContentType.Should().Contain("text/html");

        context.Response.Body.Seek(0, SeekOrigin.Begin);
        using var reader = new StreamReader(context.Response.Body);
        var html = await reader.ReadToEndAsync();

        html.Should().Contain(paymentUrl);
        html.Should().Contain("Redirecting to Khalti Payment Gateway");
        html.Should().Contain("Continue to Khalti Checkout");
    }
}

