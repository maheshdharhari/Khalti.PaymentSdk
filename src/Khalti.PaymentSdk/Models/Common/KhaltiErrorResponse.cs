using System.Text.Json;

namespace Khalti.PaymentSdk.Models.Common;

/// <summary>
/// Parsed error details returned from Khalti endpoints.
/// </summary>
public sealed class KhaltiErrorResponse
{
    /// <summary>
    /// General error message or detail string.
    /// </summary>
    public string? Detail { get; set; }

    /// <summary>
    /// Error key or classification code.
    /// </summary>
    public string? ErrorKey { get; set; }

    /// <summary>
    /// Specific field-level error messages.
    /// </summary>
    public Dictionary<string, string[]> FieldErrors { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Parses a JSON error string into a <see cref="KhaltiErrorResponse"/>.
    /// </summary>
    public static KhaltiErrorResponse Parse(string? json)
    {
        var result = new KhaltiErrorResponse();
        if (string.IsNullOrWhiteSpace(json))
        {
            result.Detail = "Empty error response from Khalti.";
            return result;
        }

        try
        {
            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;

            if (root.ValueKind == JsonValueKind.Object)
            {
                if (root.TryGetProperty("detail", out var detailProp) && detailProp.ValueKind == JsonValueKind.String)
                {
                    result.Detail = detailProp.GetString();
                }

                if (root.TryGetProperty("error_key", out var keyProp) && keyProp.ValueKind == JsonValueKind.String)
                {
                    result.ErrorKey = keyProp.GetString();
                }

                foreach (var prop in root.EnumerateObject())
                {
                    if (prop.NameEquals("detail") || prop.NameEquals("error_key"))
                    {
                        continue;
                    }

                    if (prop.Value.ValueKind == JsonValueKind.Array)
                    {
                        var messages = prop.Value.EnumerateArray()
                            .Select(e => e.ToString())
                            .ToArray();
                        result.FieldErrors[prop.Name] = messages;
                    }
                    else if (prop.Value.ValueKind == JsonValueKind.String)
                    {
                        result.FieldErrors[prop.Name] = [prop.Value.GetString()!];
                    }
                }
            }
            else
            {
                result.Detail = json;
            }
        }
        catch (JsonException)
        {
            result.Detail = json;
        }

        if (string.IsNullOrWhiteSpace(result.Detail) && result.FieldErrors.Count > 0)
        {
            var summary = string.Join("; ", result.FieldErrors.Select(kv => $"{kv.Key}: {string.Join(", ", kv.Value)}"));
            result.Detail = $"Validation error: {summary}";
        }

        return result;
    }
}
