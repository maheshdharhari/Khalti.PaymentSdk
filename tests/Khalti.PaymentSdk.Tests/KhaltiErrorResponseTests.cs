using FluentAssertions;
using Khalti.PaymentSdk.Models.Common;
using Xunit;

namespace Khalti.PaymentSdk.Tests;

public class KhaltiErrorResponseTests
{
    [Fact]
    public void Parse_ShouldExtractDetailString()
    {
        var json = """{"detail": "Authentication credentials were not provided."}""";

        var error = KhaltiErrorResponse.Parse(json);

        error.Detail.Should().Be("Authentication credentials were not provided.");
    }

    [Fact]
    public void Parse_ShouldExtractFieldValidationErrors()
    {
        var json = """
        {
            "amount": ["Amount must be greater than 0."],
            "return_url": ["Enter a valid URL."]
        }
        """;

        var error = KhaltiErrorResponse.Parse(json);

        error.FieldErrors.Should().ContainKey("amount");
        error.FieldErrors["amount"].Should().Contain("Amount must be greater than 0.");
        error.FieldErrors.Should().ContainKey("return_url");
        error.Detail.Should().Contain("amount: Amount must be greater than 0.");
    }

    [Fact]
    public void Parse_ShouldHandleEmptyOrNonJsonSafely()
    {
        var error1 = KhaltiErrorResponse.Parse("");
        var error2 = KhaltiErrorResponse.Parse("Internal Server Error HTML");

        error1.Detail.Should().NotBeNullOrWhiteSpace();
        error2.Detail.Should().Be("Internal Server Error HTML");
    }
}
