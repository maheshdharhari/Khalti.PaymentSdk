using FluentAssertions;
using Khalti.PaymentSdk.Models.Common;
using Xunit;

namespace Khalti.PaymentSdk.Tests;

public class KhaltiMoneyTests
{
    [Theory]
    [InlineData(1000, 10.00)]
    [InlineData(150, 1.50)]
    [InlineData(99, 0.99)]
    [InlineData(0, 0.00)]
    [InlineData(100000, 1000.00)]
    public void FromPaisa_ShouldComputeCorrectRupees(long paisa, decimal expectedRupees)
    {
        var money = KhaltiMoney.FromPaisa(paisa);

        money.Paisa.Should().Be(paisa);
        money.Rupees.Should().Be(expectedRupees);
    }

    [Theory]
    [InlineData(10.00, 1000)]
    [InlineData(1.50, 150)]
    [InlineData(0.99, 99)]
    [InlineData(0.00, 0)]
    [InlineData(1234.56, 123456)]
    public void FromRupees_ShouldComputeCorrectPaisa(decimal rupees, long expectedPaisa)
    {
        var money = KhaltiMoney.FromRupees(rupees);

        money.Paisa.Should().Be(expectedPaisa);
        money.Rupees.Should().Be(rupees);
    }

    [Fact]
    public void Arithmetic_ShouldWorkCorrectly()
    {
        var m1 = KhaltiMoney.FromRupees(100.50m);
        var m2 = KhaltiMoney.FromRupees(50.25m);

        var sum = m1 + m2;
        var diff = m1 - m2;

        sum.Paisa.Should().Be(15075);
        sum.Rupees.Should().Be(150.75m);

        diff.Paisa.Should().Be(5025);
        diff.Rupees.Should().Be(50.25m);
    }

    [Fact]
    public void Comparisons_ShouldWorkCorrectly()
    {
        var m1 = KhaltiMoney.FromPaisa(1000);
        var m2 = KhaltiMoney.FromPaisa(2000);
        var m3 = KhaltiMoney.FromPaisa(1000);

        (m1 < m2).Should().BeTrue();
        (m2 > m1).Should().BeTrue();
        (m1 == m3).Should().BeTrue();
        (m1 != m2).Should().BeTrue();
    }
}
