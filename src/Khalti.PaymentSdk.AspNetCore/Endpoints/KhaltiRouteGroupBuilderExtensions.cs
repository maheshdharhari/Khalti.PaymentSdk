using Khalti.PaymentSdk.Abstractions;
using Khalti.PaymentSdk.AspNetCore.Callbacks;
using Khalti.PaymentSdk.Models.Banks;
using Khalti.PaymentSdk.Models.Initiate;
using Khalti.PaymentSdk.Models.Lookup;
using Khalti.PaymentSdk.Models.Refund;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using HttpResults = Microsoft.AspNetCore.Http.Results;

namespace Khalti.PaymentSdk.AspNetCore.Endpoints;

/// <summary>
/// Route group extensions for mapping comprehensive Khalti payment gateway endpoints in ASP.NET Core applications.
/// </summary>
public static class KhaltiRouteGroupBuilderExtensions
{
    /// <summary>
    /// Maps a complete suite of Khalti payment endpoints (/initiate, /checkout, /callback, /lookup, /banks, /refund).
    /// </summary>
    /// <param name="endpoints">Endpoint route builder.</param>
    /// <param name="prefix">Route prefix (defaults to "/api/payment/khalti").</param>
    /// <param name="onPaymentVerified">Optional custom delegate invoked when a payment is verified.</param>
    public static RouteGroupBuilder MapKhaltiPaymentEndpoints(
        this IEndpointRouteBuilder endpoints,
        string prefix = "/api/payment/khalti",
        Func<KhaltiVerificationResult, HttpContext, Task<IResult>>? onPaymentVerified = null)
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        var group = endpoints.MapGroup(prefix).WithTags("Khalti Payment Gateway");

        // 1. JSON-based payment initiation
        group.MapPost("/initiate", async (
            [FromBody] KhaltiInitiatePaymentRequest request,
            IKhaltiPaymentClient khaltiClient,
            CancellationToken cancellationToken) =>
        {
            var response = await khaltiClient.InitiatePaymentAsync(request, cancellationToken).ConfigureAwait(false);
            return HttpResults.Ok(response);
        })
        .WithName("KhaltiInitiate")
        .WithSummary("Initiates a KPG-2 payment session and returns JSON redirect details.");

        // 2. Direct browser auto-redirect endpoint
        group.MapPost("/checkout", async (
            [FromBody] KhaltiInitiatePaymentRequest request,
            IKhaltiPaymentClient khaltiClient,
            CancellationToken cancellationToken) =>
        {
            var response = await khaltiClient.InitiatePaymentAsync(request, cancellationToken).ConfigureAwait(false);
            return (IResult)new KhaltiPaymentRedirectResult(response.PaymentUrl, response.Pidx);
        })
        .WithName("KhaltiCheckout")
        .WithSummary("Initiates a KPG-2 payment session and returns an auto-submitting browser redirect.");

        // 3. Return callback processor with idempotency protection
        group.MapGet("/callback", async (
            HttpContext context,
            IKhaltiPaymentClient khaltiClient,
            IKhaltiIdempotencyStore idempotencyStore,
            CancellationToken cancellationToken) =>
        {
            var payload = KhaltiCallbackParser.Parse(context.Request);

            if (string.IsNullOrWhiteSpace(payload.Pidx))
            {
                return HttpResults.BadRequest(new { error = "Missing 'pidx' parameter in Khalti callback." });
            }

            // Check idempotency store to prevent duplicate processing
            if (await idempotencyStore.HasBeenProcessedAsync(payload.Pidx, cancellationToken).ConfigureAwait(false))
            {
                return HttpResults.Ok(new
                {
                    success = true,
                    pidx = payload.Pidx,
                    transaction_id = payload.TransactionId,
                    message = "Transaction already processed idempotently."
                });
            }

            var verifyRequest = new KhaltiVerifyPaymentRequest
            {
                Pidx = payload.Pidx,
                ExpectedAmountInPaisa = payload.AmountInPaisa,
                ExpectedPurchaseOrderId = payload.PurchaseOrderId
            };

            var result = await khaltiClient.VerifyPaymentAsync(verifyRequest, cancellationToken).ConfigureAwait(false);

            if (result.IsSuccess)
            {
                await idempotencyStore.MarkAsProcessedAsync(
                    result.Pidx, 
                    result.TransactionId ?? string.Empty, 
                    cancellationToken).ConfigureAwait(false);
            }

            // Notify custom callback handler if registered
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

            if (onPaymentVerified != null)
            {
                return await onPaymentVerified(result, context).ConfigureAwait(false);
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
        })
        .WithName("KhaltiCallback")
        .WithSummary("Handles return_url redirect, enforces idempotency, and authoritatively verifies payment.");

        // 4. Server-to-server status lookup
        group.MapGet("/lookup/{pidx}", async (
            string pidx,
            IKhaltiPaymentClient khaltiClient,
            CancellationToken cancellationToken) =>
        {
            var lookup = await khaltiClient.LookupPaymentAsync(pidx, cancellationToken).ConfigureAwait(false);
            return HttpResults.Ok(lookup);
        })
        .WithName("KhaltiLookup")
        .WithSummary("Direct authoritative server-to-server query against Khalti payment lookup API.");

        // 5. Query partner banks
        group.MapGet("/banks", async (
            [FromQuery] string? type,
            IKhaltiPaymentClient khaltiClient,
            CancellationToken cancellationToken) =>
        {
            var paymentType = string.Equals(type, "mobile", StringComparison.OrdinalIgnoreCase) ||
                              string.Equals(type, "mobilecheckout", StringComparison.OrdinalIgnoreCase)
                ? KhaltiPaymentType.MobileCheckout
                : KhaltiPaymentType.Ebanking;

            var banks = await khaltiClient.GetBanksAsync(paymentType, cancellationToken).ConfigureAwait(false);
            return HttpResults.Ok(banks);
        })
        .WithName("KhaltiBanks")
        .WithSummary("Queries supported partner banks for eBanking or Mobile Banking.");

        // 6. Process refund
        group.MapPost("/refund", async (
            [FromBody] KhaltiRefundRequest request,
            IKhaltiPaymentClient khaltiClient,
            CancellationToken cancellationToken) =>
        {
            var refund = await khaltiClient.RefundPaymentAsync(request, cancellationToken).ConfigureAwait(false);
            return HttpResults.Ok(refund);
        })
        .WithName("KhaltiRefund")
        .WithSummary("Processes full or partial refunds for wallet or banking transactions.");

        return group;
    }
}

