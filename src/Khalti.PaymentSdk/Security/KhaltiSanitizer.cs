using System.Text.RegularExpressions;

namespace Khalti.PaymentSdk.Security;

/// <summary>
/// Utility for sanitizing sensitive credentials, tokens, and authorization headers in logs and diagnostics.
/// </summary>
public static class KhaltiSanitizer
{
    private static readonly Regex JsonSensitiveKeysRegex = new(
        @"(""(?:secret[_-]?key|password|pin|otp|token|mobile)"")\s*:\s*""([^""]+)""",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex QueryParamSensitiveRegex = new(
        @"(secret[_-]?key|password|token|otp|pin)=([^&]+)",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex AuthKeyHeaderRegex = new(
        @"^(Key\s+)(.+)$",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    /// <summary>
    /// Masks sensitive JSON key values with [REDACTED].
    /// </summary>
    public static string SanitizeJson(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return string.Empty;
        }

        return JsonSensitiveKeysRegex.Replace(json, "$1:\"[REDACTED]\"");
    }

    /// <summary>
    /// Masks sensitive query string parameter values with [REDACTED].
    /// </summary>
    public static string SanitizeUri(Uri? uri)
    {
        if (uri == null)
        {
            return string.Empty;
        }

        return QueryParamSensitiveRegex.Replace(uri.ToString(), "$1=[REDACTED]");
    }

    /// <summary>
    /// Sanitizes an Authorization header value (e.g. "Key test_secret_key_123" -> "Key [REDACTED]").
    /// </summary>
    public static string SanitizeAuthHeader(string? headerValue)
    {
        if (string.IsNullOrWhiteSpace(headerValue))
        {
            return string.Empty;
        }

        return AuthKeyHeaderRegex.Replace(headerValue, "$1[REDACTED]");
    }
}

