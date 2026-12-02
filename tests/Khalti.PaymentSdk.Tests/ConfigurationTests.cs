using FluentAssertions;
using Khalti.PaymentSdk.Configuration;
using Xunit;

namespace Khalti.PaymentSdk.Tests;

public class ConfigurationTests
{
    private readonly KhaltiOptionsValidator _validator = new();

    [Fact]
    public void Validator_ShouldFail_WhenSecretKeyIsEmpty()
    {
        var options = new KhaltiOptions
        {
            SecretKey = ""
        };

        var result = _validator.Validate(null, options);

        result.Failed.Should().BeTrue();
        result.FailureMessage.Should().Contain("SecretKey is required");
    }

    [Fact]
    public void Validator_ShouldFail_WhenTestKeyUsedInProduction()
    {
        var options = new KhaltiOptions
        {
            Environment = KhaltiEnvironment.Production,
            SecretKey = "test_secret_key_1234567890123456"
        };

        var result = _validator.Validate(null, options);

        result.Failed.Should().BeTrue();
        result.FailureMessage.Should().Contain("cannot be configured for Production");
    }

    [Fact]
    public void Validator_ShouldFail_WhenLiveKeyUsedInSandbox()
    {
        var options = new KhaltiOptions
        {
            Environment = KhaltiEnvironment.Sandbox,
            SecretKey = "live_secret_key_1234567890123456"
        };

        var result = _validator.Validate(null, options);

        result.Failed.Should().BeTrue();
        result.FailureMessage.Should().Contain("cannot be configured for Sandbox");
    }

    [Fact]
    public void Validator_ShouldFail_WhenInsecureCustomUrlUsedInProduction()
    {
        var options = new KhaltiOptions
        {
            Environment = KhaltiEnvironment.Production,
            SecretKey = "live_secret_key_prod123456789",
            CustomBaseUrl = "http://api.insecure.com"
        };

        var result = _validator.Validate(null, options);

        result.Failed.Should().BeTrue();
        result.FailureMessage.Should().Contain("must use HTTPS");
    }

    [Fact]
    public void Validator_ShouldPass_ForValidSandboxConfiguration()
    {
        var options = new KhaltiOptions
        {
            Environment = KhaltiEnvironment.Sandbox,
            SecretKey = "test_secret_key_sandbox123456"
        };

        var result = _validator.Validate(null, options);

        result.Succeeded.Should().BeTrue();
    }

    [Fact]
    public void GetBaseUri_ShouldReturnOfficialSandboxUrl_ByDefault()
    {
        var options = new KhaltiOptions();

        var uri = options.GetBaseUri();

        uri.ToString().Should().Be("https://dev.khalti.com/");
    }

    [Fact]
    public void GetBaseUri_ShouldReturnOfficialProductionUrl_WhenProductionSelected()
    {
        var options = new KhaltiOptions
        {
            Environment = KhaltiEnvironment.Production
        };

        var uri = options.GetBaseUri();

        uri.ToString().Should().Be("https://khalti.com/");
    }

    [Fact]
    public void ToString_ShouldRedactSecretKey()
    {
        var options = new KhaltiOptions
        {
            SecretKey = "test_secret_key_super_secret_value"
        };

        var str = options.ToString();

        str.Should().NotContain("super_secret_value");
        str.Should().Contain("test...alue");
    }
}
