using FluentAssertions;
using Khalti.PaymentSdk.Configuration;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace Khalti.PaymentSdk.Tests;

public class KhaltiOptionsExhaustiveTests
{
    private readonly KhaltiOptionsValidator _validator = new();

    [Fact]
    public void Validator_ShouldFail_WhenTimeoutIsZeroOrNegative()
    {
        var optionsZero = new KhaltiOptions { SecretKey = "test_secret_key_123", Timeout = TimeSpan.Zero };
        var optionsNeg = new KhaltiOptions { SecretKey = "test_secret_key_123", Timeout = TimeSpan.FromSeconds(-5) };

        _validator.Validate(null, optionsZero).Failed.Should().BeTrue();
        _validator.Validate(null, optionsNeg).Failed.Should().BeTrue();
    }

    [Fact]
    public void Validator_ShouldFail_WhenCustomUrlIsMalformed()
    {
        var options = new KhaltiOptions
        {
            SecretKey = "test_secret_key_123",
            CustomBaseUrl = "not-a-valid-url"
        };

        var result = _validator.Validate(null, options);

        result.Failed.Should().BeTrue();
        result.FailureMessage.Should().Contain("not a valid absolute URI");
    }

    [Fact]
    public void GetBaseUri_ShouldEnsureTrailingSlash()
    {
        var optionsNoSlash = new KhaltiOptions
        {
            CustomBaseUrl = "https://custom.gateway.example.com/api"
        };

        var uri = optionsNoSlash.GetBaseUri();

        uri.ToString().Should().Be("https://custom.gateway.example.com/api/");
    }

    [Fact]
    public void ConfigurationBinding_ShouldPopulateOptions_FromConfigurationSection()
    {
        var inMemoryConfig = new Dictionary<string, string?>
        {
            ["Khalti:Environment"] = "Production",
            ["Khalti:SecretKey"] = "live_secret_key_from_config_123",
            ["Khalti:PublicKey"] = "live_public_key_from_config_456",
            ["Khalti:Timeout"] = "00:00:45"
        };

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(inMemoryConfig)
            .Build();

        var options = new KhaltiOptions();
        configuration.GetSection(KhaltiOptions.SectionName).Bind(options);

        options.Environment.Should().Be(KhaltiEnvironment.Production);
        options.SecretKey.Should().Be("live_secret_key_from_config_123");
        options.PublicKey.Should().Be("live_public_key_from_config_456");
        options.Timeout.Should().Be(TimeSpan.FromSeconds(45));
    }

    [Fact]
    public void ToString_ShouldRedactShortKeysGracefully()
    {
        var optionsShort = new KhaltiOptions { SecretKey = "short" };
        var strShort = optionsShort.ToString();
        strShort.Should().Contain("[REDACTED]");

        var optionsEmpty = new KhaltiOptions { SecretKey = "" };
        var strEmpty = optionsEmpty.ToString();
        strEmpty.Should().Contain("[EMPTY]");
    }
}

