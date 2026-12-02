using FluentAssertions;
using Khalti.PaymentSdk.Models.Initiate;
using Khalti.PaymentSdk.Models.Lookup;
using Khalti.PaymentSdk.Serialization;
using Xunit;

namespace Khalti.PaymentSdk.Tests;

public class RequestModelSerializationTests
{
    [Fact]
    public void InitiatePaymentRequest_ShouldOmitNullOptionalFields_WhenSerialized()
    {
        var request = new KhaltiInitiatePaymentRequest
        {
            ReturnUrl = "https://example.com/return",
            WebsiteUrl = "https://example.com",
            AmountInPaisa = 1000,
            PurchaseOrderId = "ORD-MINIMAL",
            PurchaseOrderName = "Minimal Order",
            CustomerInfo = null,
            AmountBreakdown = null,
            ProductDetails = null
        };

        var json = KhaltiJsonSerializer.Serialize(request);

        json.Should().Contain("\"return_url\":\"https://example.com/return\"");
        json.Should().Contain("\"amount\":1000");
        json.Should().NotContain("customer_info");
        json.Should().NotContain("amount_breakdown");
        json.Should().NotContain("product_details");
    }

    [Fact]
    public void InitiatePaymentRequest_ShouldSerializeNestedModelsCorrectly()
    {
        var request = new KhaltiInitiatePaymentRequest
        {
            ReturnUrl = "https://example.com/return",
            WebsiteUrl = "https://example.com",
            AmountInPaisa = 10000,
            PurchaseOrderId = "ORD-NESTED",
            PurchaseOrderName = "Nested Order",
            CustomerInfo = new KhaltiCustomerInfo
            {
                Name = "Gita Sharma",
                Email = "gita@example.com",
                Phone = "9811111111"
            },
            AmountBreakdown =
            [
                new KhaltiAmountBreakdown { Label = "Base", AmountInPaisa = 9000 },
                new KhaltiAmountBreakdown { Label = "VAT", AmountInPaisa = 1000 }
            ],
            ProductDetails =
            [
                new KhaltiProductDetail
                {
                    Identity = "SKU-A",
                    Name = "Item A",
                    TotalPriceInPaisa = 5000,
                    Quantity = 1,
                    UnitPriceInPaisa = 5000
                },
                new KhaltiProductDetail
                {
                    Identity = "SKU-B",
                    Name = "Item B",
                    TotalPriceInPaisa = 5000,
                    Quantity = 2,
                    UnitPriceInPaisa = 2500
                }
            ]
        };

        var json = KhaltiJsonSerializer.Serialize(request);

        json.Should().Contain("\"name\":\"Gita Sharma\"");
        json.Should().Contain("\"phone\":\"9811111111\"");
        json.Should().Contain("\"unit_price\":2500");
        json.Should().Contain("\"quantity\":2");
        json.Should().Contain("\"total_price\":5000");
    }

    [Fact]
    public void LookupResponse_ShouldDeserializeGracefully_WithFutureUnknownFields()
    {
        var json = """
        {
            "pidx": "PIDX_FUTURE_99",
            "total_amount": 15000,
            "status": "Completed",
            "transaction_id": "TXN_9999",
            "fee": 150,
            "refunded": false,
            "future_metadata_field": "some_new_feature",
            "loyalty_points_earned": 50
        }
        """;

        var response = KhaltiJsonSerializer.Deserialize<KhaltiLookupResponse>(json);

        response.Should().NotBeNull();
        response!.Pidx.Should().Be("PIDX_FUTURE_99");
        response.TotalAmountInPaisa.Should().Be(15000);
        response.FeeInPaisa.Should().Be(150);
        response.IsCompleted.Should().BeTrue();
    }
}

