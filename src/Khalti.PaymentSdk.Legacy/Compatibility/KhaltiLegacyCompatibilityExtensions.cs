using Khalti.PaymentSdk.Legacy.Models;
using Khalti.PaymentSdk.Models.Common;

namespace Khalti.PaymentSdk.Legacy.Compatibility;

/// <summary>
/// Helper extensions for normalizing legacy v2 responses into modern payment status models.
/// </summary>
public static class KhaltiLegacyCompatibilityExtensions
{
    /// <summary>
    /// Converts a legacy verification state to <see cref="KhaltiPaymentStatus"/>.
    /// </summary>
    public static KhaltiPaymentStatus ToModernStatus(this KhaltiLegacyVerifyResponse response)
    {
        ArgumentNullException.ThrowIfNull(response);

        if (response.Refunded)
        {
            return KhaltiPaymentStatus.Refunded;
        }

        return KhaltiPaymentStatusExtensions.ParseKhaltiStatus(response.State?.Name);
    }
}
