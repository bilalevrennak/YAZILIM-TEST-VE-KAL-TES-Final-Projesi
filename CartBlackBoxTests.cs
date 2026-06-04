using ECommerceApp.Core;
using NUnit.Framework;

namespace ECommerceApp.Tests.BlackBoxTests;

[TestFixture]
public class CartBlackBoxTests
{
    [Test]
    public void AddProduct_ValidQuantity_ShouldIncreaseCartTotal()
    {
        var cart = new Cart();
        var product = new Product(1, "Keyboard", 250m, 10);

        cart.AddProduct(product, 2);

        Assert.That(cart.GetTotal(), Is.EqualTo(500m));
    }

    [Test]
    public void AddProduct_SameProductTwice_ShouldIncreaseQuantity()
    {
        var cart = new Cart();
        var product = new Product(1, "Keyboard", 250m, 10);

        cart.AddProduct(product, 1);
        cart.AddProduct(product, 2);

        Assert.That(cart.Items.Single().Quantity, Is.EqualTo(3));
        Assert.That(cart.GetTotal(), Is.EqualTo(750m));
    }

    [Test]
    public void AddProduct_ZeroQuantity_ShouldThrowArgumentException()
    {
        var cart = new Cart();
        var product = new Product(1, "Keyboard", 250m, 10);

        Assert.Throws<ArgumentException>(() => cart.AddProduct(product, 0));
    }

    [Test]
    public void AddProduct_NegativeQuantity_ShouldThrowArgumentException()
    {
        var cart = new Cart();
        var product = new Product(1, "Keyboard", 250m, 10);

        Assert.Throws<ArgumentException>(() => cart.AddProduct(product, -1));
    }

    [Test]
    public void GetTotal_EmptyCart_ShouldReturnZero()
    {
        var cart = new Cart();

        Assert.That(cart.GetTotal(), Is.EqualTo(0m));
    }

    [Test]
    public void Clear_FilledCart_ShouldMakeCartEmpty()
    {
        var cart = new Cart();
        var product = new Product(1, "Keyboard", 250m, 10);

        cart.AddProduct(product, 1);
        cart.Clear();

        Assert.That(cart.IsEmpty(), Is.True);
    }
}
