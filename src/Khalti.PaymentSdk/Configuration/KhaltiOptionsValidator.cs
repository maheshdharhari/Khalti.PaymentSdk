using Microsoft.Extensions.Options;

namespace Khalti.PaymentSdk.Configuration;

/// <summary>
/// Validates <see cref="KhaltiOptions"/> at application startup.
/// </summary>
public sealed class KhaltiOptionsValidator : IValidateOptions<KhaltiOptions>
{
    /// <inheritdoc />
    public ValidateOptionsResult Validate(string? name, KhaltiOptions options)
    {
        var failures = new List<string>();

        if (string.IsNullOrWhiteSpace(options.SecretKey))
        {
            failures.Add("Khalti SecretKey is required and cannot be empty.");
        }
        else
        {
            if (options.Environment == KhaltiEnvironment.Production && options.SecretKey.StartsWith("test_secret_key_", StringComparison.OrdinalIgnoreCase))
            {
                failures.Add("A Sandbox test secret key ('test_secret_key_...') cannot be configured for Production environment.");
            }
            else if (options.Environment == KhaltiEnvironment.Sandbox && options.SecretKey.StartsWith("live_secret_key_", StringComparison.OrdinalIgnoreCase))
            {
                failures.Add("A Live production secret key ('live_secret_key_...') cannot be configured for Sandbox environment.");
            }
        }

        if (options.Timeout <= TimeSpan.Zero)
        {
            failures.Add("Khalti HTTP Timeout must be greater than zero.");
        }

        if (!string.IsNullOrWhiteSpace(options.CustomBaseUrl))
        {
            if (!Uri.TryCreate(options.CustomBaseUrl, UriKind.Absolute, out var customUri))
            {
                failures.Add($"Khalti CustomBaseUrl '{options.CustomBaseUrl}' is not a valid absolute URI.");
            }
            else if (options.Environment == KhaltiEnvironment.Production && customUri.Scheme != Uri.UriSchemeHttps)
            {
                failures.Add($"Khalti BaseUrl must use HTTPS scheme in Production. Provided: '{options.CustomBaseUrl}'.");
            }
        }

        return failures.Count > 0
            ? ValidateOptionsResult.Fail(failures)
            : ValidateOptionsResult.Success;
    }
}
