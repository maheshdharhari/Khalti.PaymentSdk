using FluentAssertions;
using Khalti.PaymentSdk.Models.Common;
using Xunit;

namespace Khalti.PaymentSdk.Tests;

public class KhaltiPaymentStatusTests
{
    [Theory]
    [InlineData("Completed", KhaltiPaymentStatus.Completed)]
    [InlineData("completed", KhaltiPaymentStatus.Completed)]
    [InlineData("Pending", KhaltiPaymentStatus.Pending)]
    [InlineData("Initiated", KhaltiPaymentStatus.Initiated)]
    [InlineData("Expired", KhaltiPaymentStatus.Expired)]
    [InlineData("User canceled", KhaltiPaymentStatus.UserCanceled)]
    [InlineData("Canceled", KhaltiPaymentStatus.UserCanceled)]
    [InlineData("Refunded", KhaltiPaymentStatus.Refunded)]
    [InlineData("Partially Refunded", KhaltiPaymentStatus.PartiallyRefunded)]
    [InlineData("UnknownStatusX", KhaltiPaymentStatus.Unknown)]
    [InlineData(null, KhaltiPaymentStatus.Unknown)]
    [InlineData("", KhaltiPaymentStatus.Unknown)]
    public void ParseKhaltiStatus_ShouldMapAccurately(string? raw, KhaltiPaymentStatus expected)
    {
        var result = KhaltiPaymentStatusExtensions.ParseKhaltiStatus(raw);
        result.Should().Be(expected);
    }
}
