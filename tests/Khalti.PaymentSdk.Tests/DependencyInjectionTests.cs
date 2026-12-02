using FluentAssertions;
using Khalti.PaymentSdk.Abstractions;
using Khalti.PaymentSdk.Configuration;
using Khalti.PaymentSdk.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Xunit;

namespace Khalti.PaymentSdk.Tests;

public class DependencyInjectionTests
{
    [Fact]
    public void AddKhaltiPaymentSdk_ShouldRegisterClientAndOptions()
    {
        var services = new ServiceCollection();

        services.AddKhaltiPaymentSdk(options =>
        {
            options.Environment = KhaltiEnvironment.Sandbox;
            options.SecretKey = "test_secret_key_123456789";
        });

        var provider = services.BuildServiceProvider();

        var client = provider.GetService<IKhaltiPaymentClient>();
        var options = provider.GetService<IOptions<KhaltiOptions>>();

        client.Should().NotBeNull();
        options.Should().NotBeNull();
        options!.Value.Environment.Should().Be(KhaltiEnvironment.Sandbox);
        options.Value.SecretKey.Should().Be("test_secret_key_123456789");
    }
}
