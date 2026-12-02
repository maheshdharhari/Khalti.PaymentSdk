using FluentAssertions;
using Khalti.PaymentSdk.Security;
using Xunit;

namespace Khalti.PaymentSdk.Tests;

public class KhaltiSanitizerTests
{
    [Fact]
    public void SanitizeJson_ShouldRedactSensitiveKeys()
    {
        var inputJson = """
        {
            "secret_key": "live_secret_key_abcdef123456",
            "password": "SuperSecretPassword!",
            "otp": "654321",
            "token": "tok_998877",
            "amount": 1000,
            "purchase_order_id": "ORD-1"
        }
        """;

        var sanitized = KhaltiSanitizer.SanitizeJson(inputJson);

        sanitized.Should().NotContain("live_secret_key_abcdef123456");
        sanitized.Should().NotContain("SuperSecretPassword!");
        sanitized.Should().NotContain("654321");
        sanitized.Should().NotContain("tok_998877");
        sanitized.Should().Contain("\"amount\": 1000");
        sanitized.Should().Contain("\"purchase_order_id\": \"ORD-1\"");
    }

    [Fact]
    public void SanitizeUri_ShouldRedactSensitiveQueryParams()
    {
        var uri = new Uri("https://khalti.com/api/v2/test?secret_key=live_secret_key_123&token=my_token&amount=1000");

        var sanitized = KhaltiSanitizer.SanitizeUri(uri);

        sanitized.Should().NotContain("live_secret_key_123");
        sanitized.Should().NotContain("my_token");
        sanitized.Should().Contain("secret_key=[REDACTED]");
        sanitized.Should().Contain("token=[REDACTED]");
        sanitized.Should().Contain("amount=1000");
    }

    [Fact]
    public void SanitizeAuthHeader_ShouldRedactSecretKey()
    {
        var header = "Key live_secret_key_9988776655";

        var sanitized = KhaltiSanitizer.SanitizeAuthHeader(header);

        sanitized.Should().Be("Key [REDACTED]");
    }
}

