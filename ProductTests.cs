using ECommerceApp.Core;
using NUnit.Framework;

namespace ECommerceApp.Tests.UnitTests;

[TestFixture]
public class ProductTests
{
    [Test]
    public void Constructor_ValidProduct_ShouldCreateProduct()
    {
        var product = new Product(1, "Mouse", 100m, 5);

        Assert.That(product.Id, Is.EqualTo(1));
        Assert.That(product.Name, Is.EqualTo("Mouse"));
        Assert.That(product.Price, Is.EqualTo(100m));
        Assert.That(product.Stock, Is.EqualTo(5));
    }

    [Test]
    public void Constructor_ZeroId_ShouldThrowArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Product(0, "Mouse", 100m, 5));
    }

    [Test]
    public void Constructor_EmptyName_ShouldThrowArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Product(1, "", 100m, 5));
    }

    [Test]
    public void Constructor_ZeroPrice_ShouldThrowArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Product(1, "Mouse", 0m, 5));
    }

    [Test]
    public void Constructor_NegativeStock_ShouldThrowArgumentException()
    {
        // Expected: Fail
        // BUG-001: Product constructor negatif stok değerini kabul ediyor.
        Assert.Throws<ArgumentException>(() => new Product(1, "Mouse", 100m, -1));
    }

    [Test]
    public void HasEnoughStock_QuantityLessThanStock_ShouldReturnTrue()
    {
        var product = new Product(1, "Mouse", 100m, 5);

        Assert.That(product.HasEnoughStock(3), Is.True);
    }

    [Test]
    public void HasEnoughStock_QuantityGreaterThanStock_ShouldReturnFalse()
    {
        // Expected: Fail
        // BUG-002: HasEnoughStock stok miktarını quantity ile karşılaştırmıyor.
        var product = new Product(1, "Mouse", 100m, 2);

        Assert.That(product.HasEnoughStock(3), Is.False);
    }

    [Test]
    public void DecreaseStock_ValidQuantity_ShouldDecreaseStock()
    {
        var product = new Product(1, "Mouse", 100m, 5);

        product.DecreaseStock(2);

        Assert.That(product.Stock, Is.EqualTo(3));
    }
}
