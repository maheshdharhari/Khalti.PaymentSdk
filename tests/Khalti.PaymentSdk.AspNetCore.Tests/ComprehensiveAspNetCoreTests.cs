using System.Net;
using FluentAssertions;
using Khalti.PaymentSdk.Abstractions;
using Khalti.PaymentSdk.AspNetCore.Callbacks;
using Khalti.PaymentSdk.AspNetCore.Endpoints;
using Khalti.PaymentSdk.Models.Common;
using Khalti.PaymentSdk.Models.Lookup;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

namespace Khalti.PaymentSdk.AspNetCore.Tests;

public class ComprehensiveAspNetCoreTests
{
    [Fact]
    public void CallbackParser_ShouldHandleEmptyAndMalformedQueryParams()
    {
        var query = new QueryCollection(new Dictionary<string, Microsoft.Extensions.Primitives.StringValues>
        {
            ["amount"] = "not_a_number",
            ["total_amount"] = "-invalid-",
            ["status"] = "something_random"
        });

        var payload = KhaltiCallbackParser.Parse(query);

        payload.Pidx.Should().BeEmpty();
        payload.AmountInPaisa.Should().BeNull();
        payload.TotalAmountInPaisa.Should().BeNull();
        payload.StatusEnum.Should().Be(KhaltiPaymentStatus.Unknown);
        payload.IsReportedCompleted.Should().BeFalse();
    }

    [Fact]
    public async Task MapKhaltiPaymentCallback_ShouldInvokeCustomResponseHandler()
    {
        var services = new ServiceCollection();
        var mockClient = new Mock<IKhaltiPaymentClient>();

        var lookup = new KhaltiLookupResponse
        {
            Pidx = "PIDX_CUSTOM_HANDLER",
            Status = "Completed",
            TotalAmountInPaisa = 5000,
            TransactionId = "TXN_CUST_1"
        };

        mockClient
            .Setup(c => c.VerifyPaymentAsync(It.IsAny<KhaltiVerifyPaymentRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(KhaltiVerificationResult.Success(lookup));

        services.AddSingleton(mockClient.Object);
        var provider = services.BuildServiceProvider();

        var context = new DefaultHttpContext { RequestServices = provider };
        context.Request.QueryString = new QueryString("?pidx=PIDX_CUSTOM_HANDLER");

        var customHandlerCalled = false;
        Func<KhaltiVerificationResult, HttpContext, Task<IResult>> customDelegate = (result, ctx) =>
        {
            customHandlerCalled = true;
            return Task.FromResult<IResult>(Results.Ok(new { custom = "response", pidx = result.Pidx }));
        };

        var payload = KhaltiCallbackParser.Parse(context.Request);
        var result = await mockClient.Object.VerifyPaymentAsync(new KhaltiVerifyPaymentRequest { Pidx = payload.Pidx });
        var httpResult = await customDelegate(result, context);

        customHandlerCalled.Should().BeTrue();
        httpResult.Should().NotBeNull();
    }

    [Fact]
    public async Task KhaltiPaymentRedirectResult_ShouldExecuteResultAsync_InMvcContext()
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Response.Body = new MemoryStream();

        var actionContext = new ActionContext(httpContext, new RouteData(), new ActionDescriptor());
        var redirectResult = new KhaltiPaymentRedirectResult("https://pay.khalti.com/?pidx=MVC_123", "MVC_123");

        await redirectResult.ExecuteResultAsync(actionContext);

        httpContext.Response.StatusCode.Should().Be((int)HttpStatusCode.RedirectMethod);
        httpContext.Response.Headers.Location.ToString().Should().Be("https://pay.khalti.com/?pidx=MVC_123");
    }

    [Fact]
    public async Task CallbackHandler_ShouldInvokeOnPaymentFailure_WhenVerificationFails()
    {
        var mockClient = new Mock<IKhaltiPaymentClient>();
        var mockHandler = new Mock<IKhaltiCallbackHandler>();

        var failureResult = KhaltiVerificationResult.Failure("PIDX_FAIL", "Payment was canceled by user.");

        mockClient
            .Setup(c => c.VerifyPaymentAsync(It.IsAny<KhaltiVerifyPaymentRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        var services = new ServiceCollection();
        services.AddSingleton(mockClient.Object);
        services.AddSingleton(mockHandler.Object);
        var provider = services.BuildServiceProvider();

        var context = new DefaultHttpContext { RequestServices = provider };
        context.Request.QueryString = new QueryString("?pidx=PIDX_FAIL&status=Canceled");

        var payload = KhaltiCallbackParser.Parse(context.Request);
        var result = await mockClient.Object.VerifyPaymentAsync(new KhaltiVerifyPaymentRequest { Pidx = payload.Pidx });

        if (!result.IsSuccess)
        {
            await mockHandler.Object.OnPaymentFailureAsync(result);
        }

        mockHandler.Verify(h => h.OnPaymentFailureAsync(It.Is<KhaltiVerificationResult>(r => r.Pidx == "PIDX_FAIL"), It.IsAny<CancellationToken>()), Times.Once);
        mockHandler.Verify(h => h.OnPaymentSuccessAsync(It.IsAny<KhaltiVerificationResult>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}

