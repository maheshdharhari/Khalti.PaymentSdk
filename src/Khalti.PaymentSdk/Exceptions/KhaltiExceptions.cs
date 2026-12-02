using System.Net;

namespace Khalti.PaymentSdk.Exceptions;

/// <summary>
/// Root exception for all Khalti Payment SDK operations.
/// </summary>
public class KhaltiException : Exception
{
    /// <summary>
    /// Initializes a new instance of <see cref="KhaltiException"/>.
    /// </summary>
    public KhaltiException(string message) : base(message) { }

    /// <summary>
    /// Initializes a new instance of <see cref="KhaltiException"/> with an inner exception.
    /// </summary>
    public KhaltiException(string message, Exception innerException) : base(message, innerException) { }
}

/// <summary>
/// Exception thrown when SDK configuration or options are invalid.
/// </summary>
public sealed class KhaltiConfigurationException : KhaltiException
{
    public KhaltiConfigurationException(string message) : base(message) { }
    public KhaltiConfigurationException(string message, Exception innerException) : base(message, innerException) { }
}

/// <summary>
/// Exception thrown when request parameters or business validation constraints fail.
/// </summary>
public sealed class KhaltiValidationException : KhaltiException
{
    public IReadOnlyList<string> ValidationErrors { get; }

    public KhaltiValidationException(string message) : base(message)
    {
        ValidationErrors = [message];
    }

    public KhaltiValidationException(string message, IEnumerable<string> errors) : base(message)
    {
        ValidationErrors = errors.ToList().AsReadOnly();
    }
}

/// <summary>
/// Exception thrown when authentication with Khalti fails (HTTP 401 or 403).
/// </summary>
public sealed class KhaltiAuthenticationException : KhaltiException
{
    public HttpStatusCode StatusCode { get; }

    public KhaltiAuthenticationException(string message, HttpStatusCode statusCode = HttpStatusCode.Unauthorized) 
        : base(message)
    {
        StatusCode = statusCode;
    }

    public KhaltiAuthenticationException(string message, HttpStatusCode statusCode, Exception innerException) 
        : base(message, innerException)
    {
        StatusCode = statusCode;
    }
}

/// <summary>
/// Exception thrown when Khalti returns a non-success HTTP status code or API error payload.
/// </summary>
public class KhaltiApiException : KhaltiException
{
    /// <summary>
    /// Gets the HTTP response status code, if available.
    /// </summary>
    public HttpStatusCode? StatusCode { get; }

    /// <summary>
    /// Gets the raw response payload returned by Khalti.
    /// </summary>
    public string? ResponseBody { get; }

    /// <summary>
    /// Gets granular field error details, if parsed.
    /// </summary>
    public IReadOnlyDictionary<string, string[]>? FieldErrors { get; }

    public KhaltiApiException(
        string message, 
        HttpStatusCode? statusCode = null, 
        string? responseBody = null,
        IReadOnlyDictionary<string, string[]>? fieldErrors = null) 
        : base(message)
    {
        StatusCode = statusCode;
        ResponseBody = responseBody;
        FieldErrors = fieldErrors;
    }

    public KhaltiApiException(string message, Exception innerException) 
        : base(message, innerException) { }
}

/// <summary>
/// Exception thrown when a network or transport error occurs while communicating with Khalti.
/// </summary>
public sealed class KhaltiNetworkException : KhaltiException
{
    public KhaltiNetworkException(string message, Exception innerException) 
        : base(message, innerException) { }
}

/// <summary>
/// Exception thrown when a Khalti HTTP request times out.
/// </summary>
public sealed class KhaltiTimeoutException : KhaltiException
{
    public KhaltiTimeoutException(string message) : base(message) { }
    public KhaltiTimeoutException(string message, Exception innerException) : base(message, innerException) { }
}

/// <summary>
/// Exception thrown when the specified transaction or pidx does not exist (HTTP 404).
/// </summary>
public sealed class KhaltiTransactionNotFoundException : KhaltiApiException
{
    public string? Identifier { get; }

    public KhaltiTransactionNotFoundException(string message, string? identifier = null, string? responseBody = null) 
        : base(message, HttpStatusCode.NotFound, responseBody)
    {
        Identifier = identifier;
    }
}

/// <summary>
/// Exception thrown when a transaction is still in a pending state during verification.
/// </summary>
public sealed class KhaltiPaymentPendingException : KhaltiException
{
    public string Pidx { get; }

    public KhaltiPaymentPendingException(string pidx, string message) 
        : base(message)
    {
        Pidx = pidx;
    }
}

/// <summary>
/// Exception thrown when an operation is not supported by the current Khalti environment or configuration.
/// </summary>
public sealed class KhaltiUnsupportedOperationException : KhaltiException
{
    public KhaltiUnsupportedOperationException(string message) : base(message) { }
}
