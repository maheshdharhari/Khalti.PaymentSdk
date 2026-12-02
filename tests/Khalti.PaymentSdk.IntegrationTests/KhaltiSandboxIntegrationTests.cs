using FluentAssertions;
using Khalti.PaymentSdk.Abstractions;
using Khalti.PaymentSdk.Configuration;
using Khalti.PaymentSdk.DependencyInjection;
using Khalti.PaymentSdk.Models.Banks;
using Khalti.PaymentSdk.Models.Initiate;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Khalti.PaymentSdk.IntegrationTests;

public class KhaltiSandboxIntegrationTests
{
    private readonly string? _sandboxSecretKey = Environment.GetEnvironmentVariable("KHALTI_SANDBOX_SECRET_KEY");

    [Fact]
    public async Task GetBanksAsync_PublicEndpoint_ShouldReturnPartnerBanksFromSandbox()
    {
        // Public bank list does not require credentials
        var services = new ServiceCollection();
        services.AddKhaltiPaymentSdk(options =>
        {
            options.Environment = KhaltiEnvironment.Sandbox;
            options.SecretKey = "test_secret_key_dummy_for_public_call";
        });

        var provider = services.BuildServiceProvider();
        var client = provider.GetRequiredService<IKhaltiPaymentClient>();

        var bankList = await client.GetBanksAsync(KhaltiPaymentType.Ebanking);

        bankList.Should().NotBeNull();
        bankList.Records.Should().NotBeNull();
    }

    [Fact]
    public async Task InitiateAndLookupPayment_ShouldSucceed_WhenValidSandboxCredentialsProvided()
    {
        if (string.IsNullOrWhiteSpace(_sandboxSecretKey))
        {
            // Opt-in test: Skipped safely when real sandbox credentials are not set in environment
            return;
        }

        var services = new ServiceCollection();
        services.AddKhaltiPaymentSdk(options =>
        {
            options.Environment = KhaltiEnvironment.Sandbox;
            options.SecretKey = _sandboxSecretKey;
        });

        var provider = services.BuildServiceProvider();
        var client = provider.GetRequiredService<IKhaltiPaymentClient>();

        var initiateRequest = new KhaltiInitiatePaymentRequest
        {
            ReturnUrl = "https://example.com/callback",
            WebsiteUrl = "https://example.com",
            AmountInPaisa = 1000,
            PurchaseOrderId = $"TEST-ORDER-{Guid.NewGuid():N}",
            PurchaseOrderName = "Integration Test Product",
            CustomerInfo = new KhaltiCustomerInfo
            {
                Name = "Integration Tester",
                Email = "test@khalti.com",
                Phone = "9800000001"
            }
        };

        var initiateResponse = await client.InitiatePaymentAsync(initiateRequest);
        initiateResponse.Pidx.Should().NotBeNullOrWhiteSpace();
        initiateResponse.PaymentUrl.Should().StartWith("https://pay.khalti.com/");

        var lookupResponse = await client.LookupPaymentAsync(initiateResponse.Pidx);
        lookupResponse.Pidx.Should().Be(initiateResponse.Pidx);
        lookupResponse.TotalAmountInPaisa.Should().Be(1000);
    }
}
