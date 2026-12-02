using Khalti.PaymentSdk.Models.Lookup;

namespace Khalti.PaymentSdk.AspNetCore.Callbacks;

/// <summary>
/// Domain callback processor interface for handling Khalti payment verification outcomes.
/// </summary>
public interface IKhaltiCallbackHandler
{
    /// <summary>
    /// Invoked when a payment has been authoritatively verified as completed and passed all validation checks.
    /// </summary>
    /// <param name="result">The verified payment outcome.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task OnPaymentSuccessAsync(KhaltiVerificationResult result, CancellationToken cancellationToken = default);

    /// <summary>
    /// Invoked when a payment verification fails or is incomplete (e.g. pending, canceled, amount mismatch).
    /// </summary>
    /// <param name="result">The verification failure details.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task OnPaymentFailureAsync(KhaltiVerificationResult result, CancellationToken cancellationToken = default);
}
