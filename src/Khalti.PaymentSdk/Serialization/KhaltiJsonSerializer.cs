using System.Text.Json;
using System.Text.Json.Serialization;

namespace Khalti.PaymentSdk.Serialization;

/// <summary>
/// Provides configured JSON serialization settings for Khalti API requests and responses.
/// </summary>
public static class KhaltiJsonSerializer
{
    private static readonly JsonSerializerOptions DefaultOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = false
    };

    /// <summary>
    /// Gets the shared default <see cref="JsonSerializerOptions"/>.
    /// </summary>
    public static JsonSerializerOptions Options => DefaultOptions;

    /// <summary>
    /// Serializes an object to JSON using Khalti options.
    /// </summary>
    public static string Serialize<T>(T value)
    {
        return JsonSerializer.Serialize(value, DefaultOptions);
    }

    /// <summary>
    /// Deserializes JSON string to target type using Khalti options.
    /// </summary>
    public static T? Deserialize<T>(string json)
    {
        return JsonSerializer.Deserialize<T>(json, DefaultOptions);
    }
}
