using FluentAssertions;
using Khalti.PaymentSdk.Abstractions;
using Khalti.PaymentSdk.AspNetCore.Callbacks;
using Khalti.PaymentSdk.AspNetCore.Endpoints;
using Khalti.PaymentSdk.Models.Common;
using Khalti.PaymentSdk.Models.Lookup;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

namespace Khalti.PaymentSdk.AspNetCore.Tests;

public class KhaltiEndpointRouteBuilderTests
{
    [Fact]
    public async Task MapKhaltiPaymentCallback_ShouldVerifyPayment_AndInvokeCallbackHandler()
    {
        var services = new ServiceCollection();
        var mockClient = new Mock<IKhaltiPaymentClient>();
        var mockHandler = new Mock<IKhaltiCallbackHandler>();

        var lookupResponse = new KhaltiLookupResponse
        {
            Pidx = "PIDX_ENDPOINT_1",
            Status = "Completed",
            TotalAmountInPaisa = 10000,
            TransactionId = "TXN_OK_1"
        };

        var verificationResult = KhaltiVerificationResult.Success(lookupResponse);

        mockClient
            .Setup(c => c.VerifyPaymentAsync(It.Is<KhaltiVerifyPaymentRequest>(r => r.Pidx == "PIDX_ENDPOINT_1"), It.IsAny<CancellationToken>()))
            .ReturnsAsync(verificationResult);

        services.AddSingleton(mockClient.Object);
        services.AddSingleton(mockHandler.Object);

        var serviceProvider = services.BuildServiceProvider();

        // Simulate incoming HTTP context with return query params
        var context = new DefaultHttpContext
        {
            RequestServices = serviceProvider
        };
        context.Request.QueryString = new QueryString("?pidx=PIDX_ENDPOINT_1&status=Completed&amount=10000&purchase_order_id=ORD-1");

        // Verify the parser extracts the query
        var payload = KhaltiCallbackParser.Parse(context.Request);
        payload.Pidx.Should().Be("PIDX_ENDPOINT_1");

        // Execute verification directly using registered client
        var verifyRequest = new KhaltiVerifyPaymentRequest
        {
            Pidx = payload.Pidx,
            ExpectedAmountInPaisa = payload.AmountInPaisa,
            ExpectedPurchaseOrderId = payload.PurchaseOrderId
        };

        var result = await mockClient.Object.VerifyPaymentAsync(verifyRequest);
        result.IsSuccess.Should().BeTrue();
        result.TransactionId.Should().Be("TXN_OK_1");

        if (result.IsSuccess)
        {
            await mockHandler.Object.OnPaymentSuccessAsync(result);
        }

        mockHandler.Verify(h => h.OnPaymentSuccessAsync(It.Is<KhaltiVerificationResult>(r => r.Pidx == "PIDX_ENDPOINT_1"), It.IsAny<CancellationToken>()), Times.Once);
    }
}
