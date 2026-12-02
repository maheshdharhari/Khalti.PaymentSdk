namespace Khalti.PaymentSdk.Configuration;

/// <summary>
/// Configuration options for the Khalti Payment SDK.
/// </summary>
public sealed class KhaltiOptions
{
    /// <summary>
    /// Configuration section name in application settings (e.g., appsettings.json).
    /// </summary>
    public const string SectionName = "Khalti";

    /// <summary>
    /// Official Sandbox base URL: https://dev.khalti.com
    /// </summary>
    public const string SandboxBaseUrl = "https://dev.khalti.com";

    /// <summary>
    /// Official Production base URL: https://khalti.com
    /// </summary>
    public const string ProductionBaseUrl = "https://khalti.com";

    /// <summary>
    /// Gets or sets the target environment (Sandbox or Production).
    /// Defaults to <see cref="KhaltiEnvironment.Sandbox"/>.
    /// </summary>
    public KhaltiEnvironment Environment { get; set; } = KhaltiEnvironment.Sandbox;

    /// <summary>
    /// Gets or sets the Khalti Merchant Secret Key.
    /// Sandbox keys typically start with "test_secret_key_", and Production keys start with "live_secret_key_".
    /// </summary>
    public string SecretKey { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the optional Khalti Merchant Public Key.
    /// Typically used for client-side widgets or mobile SDK handshakes.
    /// </summary>
    public string? PublicKey { get; set; }

    /// <summary>
    /// Gets or sets an optional custom base URL override.
    /// When null or whitespace, the official environment URL will be resolved.
    /// </summary>
    public string? CustomBaseUrl { get; set; }

    /// <summary>
    /// Gets or sets the HTTP request timeout.
    /// Defaults to 30 seconds.
    /// </summary>
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);

    /// <summary>
    /// Resolves the effective base <see cref="Uri"/> according to the configured environment and optional custom URL.
    /// </summary>
    public Uri GetBaseUri()
    {
        if (!string.IsNullOrWhiteSpace(CustomBaseUrl))
        {
            return new Uri(CustomBaseUrl.TrimEnd('/') + "/");
        }

        var url = Environment switch
        {
            KhaltiEnvironment.Production => ProductionBaseUrl,
            KhaltiEnvironment.Sandbox => SandboxBaseUrl,
            _ => SandboxBaseUrl
        };

        return new Uri(url.TrimEnd('/') + "/");
    }

    /// <summary>
    /// Returns a string representation of options with sensitive secret keys redacted.
    /// </summary>
    public override string ToString()
    {
        var maskedSecret = string.IsNullOrEmpty(SecretKey)
            ? "[EMPTY]"
            : SecretKey.Length <= 8
                ? "[REDACTED]"
                : $"{SecretKey[..4]}...{SecretKey[^4..]}";

        return $"KhaltiOptions {{ Environment: {Environment}, BaseUri: {GetBaseUri()}, SecretKey: {maskedSecret}, Timeout: {Timeout.TotalSeconds}s }}";
    }
}
