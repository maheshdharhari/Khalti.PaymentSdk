using System.Net;
using FluentAssertions;
using Khalti.PaymentSdk.Configuration;
using Khalti.PaymentSdk.Http;
using Khalti.PaymentSdk.Models.Initiate;
using Microsoft.Extensions.Options;
using Xunit;

namespace Khalti.PaymentSdk.ContractTests;

public class PaymentInitiationContractTests
{
    private const string SecretKey = "test_secret_key_778899aabbcc";

    [Fact]
    public async Task InitiatePaymentAsync_ShouldSendCorrectRequestAndParseResponse()
    {
        // Wire response according to official Khalti docs
        var officialResponseJson = """
        {
            "pidx": "H6Jkx9b4R8G4v6j5K2m1Q9",
            "payment_url": "https://pay.khalti.com/?pidx=H6Jkx9b4R8G4v6j5K2m1Q9",
            "expires_at": "2026-10-27T13:45:00Z",
            "expires_in": 10800
        }
        """;

        var handler = TestHttpMessageHandler.ReturningJson(officialResponseJson);

        var options = Options.Create(new KhaltiOptions
        {
            Environment = KhaltiEnvironment.Sandbox,
            SecretKey = SecretKey
        });

        var authHandler = new KhaltiAuthHandler(options) { InnerHandler = handler };
        var httpClient = new HttpClient(authHandler) { BaseAddress = options.Value.GetBaseUri() };
        var client = new KhaltiPaymentClient(httpClient, options);

        var request = new KhaltiInitiatePaymentRequest
        {
            ReturnUrl = "https://merchant.example.com/payment/callback",
            WebsiteUrl = "https://merchant.example.com",
            AmountInPaisa = 10000,
            PurchaseOrderId = "ORDER-2026-001",
            PurchaseOrderName = "Premium Annual Membership",
            CustomerInfo = new KhaltiCustomerInfo
            {
                Name = "Ram Bahadur",
                Email = "ram@example.com",
                Phone = "9800000001"
            },
            AmountBreakdown =
            [
                new KhaltiAmountBreakdown { Label = "Base Price", AmountInPaisa = 9000 },
                new KhaltiAmountBreakdown { Label = "VAT", AmountInPaisa = 1000 }
            ],
            ProductDetails =
            [
                new KhaltiProductDetail
                {
                    Identity = "SKU-MEM-01",
                    Name = "Annual Plan",
                    TotalPriceInPaisa = 10000,
                    Quantity = 1,
                    UnitPriceInPaisa = 10000
                }
            ]
        };

        var response = await client.InitiatePaymentAsync(request);

        // Verify HTTP Wire request
        handler.LastRequest.Should().NotBeNull();
        handler.LastRequest!.Method.Should().Be(HttpMethod.Post);
        handler.LastRequest.RequestUri!.ToString().Should().Be("https://dev.khalti.com/api/v2/epayment/initiate/");
        handler.LastRequest.Headers.GetValues("Authorization").First().Should().Be($"Key {SecretKey}");

        // Verify JSON request body contents
        handler.LastRequestBody.Should().Contain("\"return_url\":\"https://merchant.example.com/payment/callback\"");
        handler.LastRequestBody.Should().Contain("\"amount\":10000");
        handler.LastRequestBody.Should().Contain("\"purchase_order_id\":\"ORDER-2026-001\"");
        handler.LastRequestBody.Should().Contain("\"name\":\"Ram Bahadur\"");

        // Verify Parsed Response
        response.Pidx.Should().Be("H6Jkx9b4R8G4v6j5K2m1Q9");
        response.PaymentUrl.Should().Be("https://pay.khalti.com/?pidx=H6Jkx9b4R8G4v6j5K2m1Q9");
        response.ExpiresIn.Should().Be(10800);
    }
}
