using ECommerceApp.Core;
using NUnit.Framework;

namespace ECommerceApp.Tests.UnitTests;

[TestFixture]
public class DiscountServiceTests
{
    [Test]
    public void ApplyDiscount_ZeroDiscount_ShouldReturnSameAmount()
    {
        var service = new DiscountService();

        var result = service.ApplyDiscount(100m, 0m);

        Assert.That(result, Is.EqualTo(100m));
    }

    [Test]
    public void ApplyDiscount_TenPercent_ShouldReturnNinety()
    {
        // Expected: Fail
        // BUG-004: İndirim iki kere uygulanıyor.
        var service = new DiscountService();

        var result = service.ApplyDiscount(100m, 0.10m);

        Assert.That(result, Is.EqualTo(90m));
    }

    [Test]
    public void ApplyDiscount_HundredPercent_ShouldReturnZero()
    {
        var service = new DiscountService();

        var result = service.ApplyDiscount(100m, 1m);

        Assert.That(result, Is.EqualTo(0m));
    }

    [Test]
    public void ApplyDiscount_DiscountGreaterThanOne_ShouldThrowArgumentException()
    {
        var service = new DiscountService();

        Assert.Throws<ArgumentException>(() => service.ApplyDiscount(100m, 1.1m));
    }

    [Test]
    public void ApplyDiscount_NegativeDiscount_ShouldThrowArgumentException()
    {
        // Expected: Fail
        // BUG-003: Negatif indirim oranı reddedilmiyor.
        var service = new DiscountService();

        Assert.Throws<ArgumentException>(() => service.ApplyDiscount(100m, -0.10m));
    }
}
