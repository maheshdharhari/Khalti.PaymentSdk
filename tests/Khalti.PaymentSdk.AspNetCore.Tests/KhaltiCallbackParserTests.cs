using FluentAssertions;
using Khalti.PaymentSdk.AspNetCore.Callbacks;
using Khalti.PaymentSdk.Models.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using Xunit;

namespace Khalti.PaymentSdk.AspNetCore.Tests;

public class KhaltiCallbackParserTests
{
    [Fact]
    public void Parse_FromQueryCollection_ShouldExtractAllFieldsCorrectly()
    {
        var queryDictionary = new Dictionary<string, StringValues>
        {
            ["pidx"] = "PIDX_12345",
            ["status"] = "Completed",
            ["transaction_id"] = "TXN_7788",
            ["amount"] = "10000",
            ["total_amount"] = "10000",
            ["mobile"] = "9800000001",
            ["purchase_order_id"] = "ORD-001",
            ["purchase_order_name"] = "Premium Pass"
        };

        var queryCollection = new QueryCollection(queryDictionary);

        var payload = KhaltiCallbackParser.Parse(queryCollection);

        payload.Pidx.Should().Be("PIDX_12345");
        payload.Status.Should().Be("Completed");
        payload.StatusEnum.Should().Be(KhaltiPaymentStatus.Completed);
        payload.IsReportedCompleted.Should().BeTrue();
        payload.TransactionId.Should().Be("TXN_7788");
        payload.AmountInPaisa.Should().Be(10000);
        payload.TotalAmountInPaisa.Should().Be(10000);
        payload.Mobile.Should().Be("9800000001");
        payload.PurchaseOrderId.Should().Be("ORD-001");
        payload.PurchaseOrderName.Should().Be("Premium Pass");
    }

    [Fact]
    public void Parse_FromQueryCollection_ShouldFallbackToTidx_WhenTransactionIdMissing()
    {
        var queryDictionary = new Dictionary<string, StringValues>
        {
            ["pidx"] = "PIDX_12345",
            ["status"] = "Completed",
            ["tidx"] = "TIDX_ALTERNATIVE_ID",
            ["amount"] = "5000"
        };

        var queryCollection = new QueryCollection(queryDictionary);

        var payload = KhaltiCallbackParser.Parse(queryCollection);

        payload.TransactionId.Should().Be("TIDX_ALTERNATIVE_ID");
    }

    [Fact]
    public void Parse_FromUri_ShouldExtractQueryParamsAccurately()
    {
        var uri = new Uri("https://merchant.example.com/payment/callback?pidx=PIDX_URI_99&status=User%20canceled&amount=2500&purchase_order_id=ORD-99");

        var payload = KhaltiCallbackParser.Parse(uri);

        payload.Pidx.Should().Be("PIDX_URI_99");
        payload.Status.Should().Be("User canceled");
        payload.StatusEnum.Should().Be(KhaltiPaymentStatus.UserCanceled);
        payload.IsReportedCompleted.Should().BeFalse();
        payload.AmountInPaisa.Should().Be(2500);
        payload.PurchaseOrderId.Should().Be("ORD-99");
    }
}
