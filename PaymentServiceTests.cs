using ECommerceApp.Core;
using NUnit.Framework;

namespace ECommerceApp.Tests.UnitTests;

[TestFixture]
public class PaymentServiceTests
{
    [Test]
    public void Pay_PositiveAmount_ShouldReturnTrue()
    {
        var service = new PaymentService();

        Assert.That(service.Pay(100m), Is.True);
    }

    [Test]
    public void Pay_ZeroAmount_ShouldReturnFalse()
    {
        // Expected: Fail
        // BUG-005: 0 TL ödeme kabul ediliyor.
        var service = new PaymentService();

        Assert.That(service.Pay(0m), Is.False);
    }

    [Test]
    public void Pay_NegativeAmount_ShouldReturnFalse()
    {
        var service = new PaymentService();

        Assert.That(service.Pay(-1m), Is.False);
    }
}
