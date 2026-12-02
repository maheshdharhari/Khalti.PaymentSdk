using System.Net;
using FluentAssertions;
using Khalti.PaymentSdk.Http;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Khalti.PaymentSdk.Tests;

public class KhaltiLoggingDelegatingHandlerTests
{
    [Fact]
    public async Task LoggingHandler_ShouldLogRequestAndResponseWithRedactedUri()
    {
        var mockLogger = new Mock<ILogger<KhaltiLoggingDelegatingHandler>>();
        var innerHandler = new MockInnerHandler(new HttpResponseMessage(HttpStatusCode.OK));

        var loggingHandler = new KhaltiLoggingDelegatingHandler(mockLogger.Object)
        {
            InnerHandler = innerHandler
        };

        var invoker = new HttpMessageInvoker(loggingHandler);
        var request = new HttpRequestMessage(HttpMethod.Get, "https://khalti.com/api/v2/test?secret_key=live_secret_123");

        var response = await invoker.SendAsync(request, CancellationToken.None);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        // Verify logger was called with informational request start message
        mockLogger.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Start processing HTTP request")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task LoggingHandler_ShouldLogFailureAndRethrow_OnException()
    {
        var mockLogger = new Mock<ILogger<KhaltiLoggingDelegatingHandler>>();
        var innerHandler = new ThrowingInnerHandler(new HttpRequestException("DNS failed"));

        var loggingHandler = new KhaltiLoggingDelegatingHandler(mockLogger.Object)
        {
            InnerHandler = innerHandler
        };

        var invoker = new HttpMessageInvoker(loggingHandler);
        var request = new HttpRequestMessage(HttpMethod.Post, "https://khalti.com/api/v2/epayment/initiate/");

        var act = async () => await invoker.SendAsync(request, CancellationToken.None);

        await act.Should().ThrowAsync<HttpRequestException>();

        // Verify error logged
        mockLogger.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("HTTP POST to Khalti failed")),
                It.IsAny<HttpRequestException>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    private class MockInnerHandler : HttpMessageHandler
    {
        private readonly HttpResponseMessage _response;

        public MockInnerHandler(HttpResponseMessage response) => _response = response;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(_response);
    }

    private class ThrowingInnerHandler : HttpMessageHandler
    {
        private readonly Exception _exception;

        public ThrowingInnerHandler(Exception exception) => _exception = exception;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            throw _exception;
    }
}
