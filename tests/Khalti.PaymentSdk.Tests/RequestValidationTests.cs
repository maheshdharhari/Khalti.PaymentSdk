using FluentAssertions;
using Khalti.PaymentSdk.Exceptions;
using Khalti.PaymentSdk.Models.Initiate;
using Khalti.PaymentSdk.Models.Refund;
using Xunit;

namespace Khalti.PaymentSdk.Tests;

public class RequestValidationTests
{
    [Fact]
    public void InitiatePaymentRequest_ShouldThrow_WhenFieldsAreMissing()
    {
        var request = new KhaltiInitiatePaymentRequest();

        var act = () => request.Validate();

        var ex = act.Should().Throw<KhaltiValidationException>().Which;
        ex.ValidationErrors.Should().Contain(e => e.Contains("ReturnUrl"));
        ex.ValidationErrors.Should().Contain(e => e.Contains("WebsiteUrl"));
        ex.ValidationErrors.Should().Contain(e => e.Contains("AmountInPaisa"));
        ex.ValidationErrors.Should().Contain(e => e.Contains("PurchaseOrderId"));
        ex.ValidationErrors.Should().Contain(e => e.Contains("PurchaseOrderName"));
    }

    [Fact]
    public void InitiatePaymentRequest_ShouldThrow_WhenAmountBreakdownDoesNotMatchTotal()
    {
        var request = new KhaltiInitiatePaymentRequest
        {
            ReturnUrl = "https://example.com/return",
            WebsiteUrl = "https://example.com",
            AmountInPaisa = 10000,
            PurchaseOrderId = "ORD-1",
            PurchaseOrderName = "Order 1",
            AmountBreakdown =
            [
                new KhaltiAmountBreakdown { Label = "Mark Price", AmountInPaisa = 8000 },
                new KhaltiAmountBreakdown { Label = "VAT", AmountInPaisa = 1000 } // Total is 9000, mismatch!
            ]
        };

        var act = () => request.Validate();

        var ex = act.Should().Throw<KhaltiValidationException>().Which;
        ex.ValidationErrors.Should().Contain(e => e.Contains("does not match total AmountInPaisa"));
    }

    [Fact]
    public void InitiatePaymentRequest_ShouldPass_WhenAllFieldsAreValid()
    {
        var request = new KhaltiInitiatePaymentRequest
        {
            ReturnUrl = "https://example.com/return",
            WebsiteUrl = "https://example.com",
            AmountInPaisa = 10000,
            PurchaseOrderId = "ORD-1",
            PurchaseOrderName = "Order 1",
            AmountBreakdown =
            [
                new KhaltiAmountBreakdown { Label = "Mark Price", AmountInPaisa = 9000 },
                new KhaltiAmountBreakdown { Label = "VAT", AmountInPaisa = 1000 }
            ]
        };

        var act = () => request.Validate();

        act.Should().NotThrow();
    }

    [Fact]
    public void RefundRequest_ShouldThrow_WhenTransactionIdIsEmpty()
    {
        var request = new KhaltiRefundRequest
        {
            TransactionId = ""
        };

        var act = () => request.Validate();

        act.Should().Throw<KhaltiValidationException>().WithMessage("*TransactionId is required*");
    }

    [Fact]
    public void RefundRequest_ShouldThrow_WhenAmountIsZeroOrNegative()
    {
        var request = new KhaltiRefundRequest
        {
            TransactionId = "TXN_123",
            AmountInPaisa = -50
        };

        var act = () => request.Validate();

        act.Should().Throw<KhaltiValidationException>().WithMessage("*must be strictly positive*");
    }

    [Fact]
    public void RefundRequest_ShouldPass_ForFullAndPartialRefunds()
    {
        var fullRefund = new KhaltiRefundRequest { TransactionId = "TXN_123" };
        var partialRefund = new KhaltiRefundRequest { TransactionId = "TXN_123", AmountInPaisa = 5000 };

        var actFull = () => fullRefund.Validate();
        var actPartial = () => partialRefund.Validate();

        actFull.Should().NotThrow();
        actPartial.Should().NotThrow();
    }
}
