using Khalti.PaymentSdk.Abstractions;
using Khalti.PaymentSdk.AspNetCore.Callbacks;
using Khalti.PaymentSdk.Models.Lookup;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using HttpResults = Microsoft.AspNetCore.Http.Results;

namespace Khalti.PaymentSdk.AspNetCore.Endpoints;

/// <summary>
/// Minimal API extension methods for mapping Khalti return URL endpoints.
/// </summary>
public static class KhaltiEndpointRouteBuilderExtensions
{
    /// <summary>
    /// Maps a GET endpoint to process Khalti return_url callbacks, automatically executing authoritative server-to-server verification.
    /// </summary>
    /// <param name="endpoints">The route endpoint builder.</param>
    /// <param name="pattern">Route pattern (e.g., "/payment/khalti-callback").</param>
    /// <param name="responseHandler">Optional delegate to produce custom HTTP responses based on the verification result.</param>
    public static RouteHandlerBuilder MapKhaltiPaymentCallback(
        this IEndpointRouteBuilder endpoints,
        string pattern,
        Func<KhaltiVerificationResult, HttpContext, Task<IResult>>? responseHandler = null)
    {
        ArgumentNullException.ThrowIfNull(endpoints);
        ArgumentException.ThrowIfNullOrWhiteSpace(pattern);

        return endpoints.MapGet(pattern, async (
            HttpContext context,
            IKhaltiPaymentClient paymentClient,
            CancellationToken cancellationToken) =>
        {
            var payload = KhaltiCallbackParser.Parse(context.Request);

            if (string.IsNullOrWhiteSpace(payload.Pidx))
            {
                return HttpResults.BadRequest(new { error = "Missing 'pidx' parameter in Khalti callback request." });
            }

            var verifyRequest = new KhaltiVerifyPaymentRequest
            {
                Pidx = payload.Pidx,
                ExpectedAmountInPaisa = payload.AmountInPaisa,
                ExpectedPurchaseOrderId = payload.PurchaseOrderId
            };

            var result = await paymentClient.VerifyPaymentAsync(verifyRequest, cancellationToken).ConfigureAwait(false);

            // Notify custom callback handler if registered in DI
            var customHandler = context.RequestServices.GetService<IKhaltiCallbackHandler>();
            if (customHandler != null)
            {
                if (result.IsSuccess)
                {
                    await customHandler.OnPaymentSuccessAsync(result, cancellationToken).ConfigureAwait(false);
                }
                else
                {
                    await customHandler.OnPaymentFailureAsync(result, cancellationToken).ConfigureAwait(false);
                }
            }

            if (responseHandler != null)
            {
                return await responseHandler(result, context).ConfigureAwait(false);
            }

            return result.IsSuccess
                ? HttpResults.Ok(new
                {
                    success = true,
                    pidx = result.Pidx,
                    transaction_id = result.TransactionId,
                    amount = result.VerifiedAmountInPaisa,
                    status = result.RawStatus
                })
                : HttpResults.UnprocessableEntity(new
                {
                    success = false,
                    pidx = result.Pidx,
                    status = result.RawStatus,
                    message = result.Message
                });
        });
    }
}
