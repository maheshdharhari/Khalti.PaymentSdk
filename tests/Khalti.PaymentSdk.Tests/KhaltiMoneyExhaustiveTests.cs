using FluentAssertions;
using Khalti.PaymentSdk.Models.Common;
using Xunit;

namespace Khalti.PaymentSdk.Tests;

public class KhaltiMoneyExhaustiveTests
{
    [Fact]
    public void FromRupees_ShouldRoundHalfAwayFromZero_ForFractionalPaisa()
    {
        // 10.555 Rupees = 1055.5 Paisa -> should round to 1056 Paisa
        var m1 = KhaltiMoney.FromRupees(10.555m);
        m1.Paisa.Should().Be(1056);

        // 10.554 Rupees = 1055.4 Paisa -> should round to 1055 Paisa
        var m2 = KhaltiMoney.FromRupees(10.554m);
        m2.Paisa.Should().Be(1055);
    }

    [Fact]
    public void LargeValues_ShouldCalculateAccurately_WithoutOverflow()
    {
        // 100 million NPR = 10 billion paisa
        var rupees = 100_000_000m;
        var money = KhaltiMoney.FromRupees(rupees);

        money.Paisa.Should().Be(10_000_000_000L);
        money.Rupees.Should().Be(rupees);
    }

    [Fact]
    public void NegativeValues_ShouldBeSupportedForAdjustments()
    {
        var m = KhaltiMoney.FromRupees(-50.25m);

        m.Paisa.Should().Be(-5025);
        m.Rupees.Should().Be(-50.25m);
    }

    [Fact]
    public void EqualsAndHashCode_ShouldBeConsistent()
    {
        var m1 = KhaltiMoney.FromPaisa(5000);
        var m2 = KhaltiMoney.FromRupees(50.00m);
        var m3 = KhaltiMoney.FromPaisa(5001);

        m1.Equals(m2).Should().BeTrue();
        m1.Equals((object)m2).Should().BeTrue();
        m1.GetHashCode().Should().Be(m2.GetHashCode());

        m1.Equals(m3).Should().BeFalse();
        m1.Equals(null).Should().BeFalse();
        m1.Equals("not money").Should().BeFalse();
    }

    [Fact]
    public void Operators_ShouldEvaluateCorrectly()
    {
        var m1 = KhaltiMoney.FromPaisa(100);
        var m2 = KhaltiMoney.FromPaisa(200);
        var m3 = KhaltiMoney.FromPaisa(100);

        (m1 < m2).Should().BeTrue();
        (m1 <= m2).Should().BeTrue();
        (m1 <= m3).Should().BeTrue();
        (m2 > m1).Should().BeTrue();
        (m2 >= m1).Should().BeTrue();
        (m1 >= m3).Should().BeTrue();
        (m1 == m3).Should().BeTrue();
        (m1 != m2).Should().BeTrue();
    }

    [Fact]
    public void ToString_ShouldFormatNprCorrectly()
    {
        var m = KhaltiMoney.FromRupees(1234.50m);
        var str = m.ToString();

        str.Should().Be("NPR 1,234.50 (123450 Paisa)");
    }
}

