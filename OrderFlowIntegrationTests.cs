using ECommerceApp.Core;
using NUnit.Framework;

namespace ECommerceApp.Tests.IntegrationTests;

[TestFixture]
public class OrderFlowIntegrationTests
{
    [Test]
    public void FullOrderProcess_ValidCart_ShouldCompleteOrderDecreaseStockAndClearCart()
    {
        var product = new Product(1, "Headset", 300m, 5);
        var cart = new Cart();
        cart.AddProduct(product, 1);

        var orderService = new OrderService(new DiscountService(), new PaymentService());

        var order = orderService.PlaceOrder(cart, 0m);

        Assert.That(order.IsPaid, Is.True);
        Assert.That(product.Stock, Is.EqualTo(4));
        Assert.That(cart.IsEmpty(), Is.True);
    }

    [Test]
    public void FullOrderProcess_QuantityGreaterThanStock_ShouldFail()
    {
        // Expected: Fail
        // BUG-002: Stoktan fazla siparişe izin veriliyor.
        var product = new Product(1, "Headset", 300m, 1);
        var cart = new Cart();
        cart.AddProduct(product, 2);

        var orderService = new OrderService(new DiscountService(), new PaymentService());

        Assert.Throws<InvalidOperationException>(() => orderService.PlaceOrder(cart, 0m));
    }

    [Test]
    public void FullOrderProcess_WithDiscount_ShouldCalculateCorrectTotalAfterDiscount()
    {
        // Expected: Fail
        // BUG-004: İndirim iki kere uygulanıyor.
        var product = new Product(1, "Speaker", 200m, 5);
        var cart = new Cart();
        cart.AddProduct(product, 1);

        var orderService = new OrderService(new DiscountService(), new PaymentService());
        var order = orderService.PlaceOrder(cart, 0.25m);

        Assert.That(order.TotalAfterDiscount, Is.EqualTo(150m));
    }

    [Test]
    public void FullOrderProcess_MultipleProducts_ShouldCalculateTotalAndClearCart()
    {
        var mouse = new Product(1, "Mouse", 100m, 5);
        var keyboard = new Product(2, "Keyboard", 200m, 5);
        var cart = new Cart();

        cart.AddProduct(mouse, 1);
        cart.AddProduct(keyboard, 2);

        var orderService = new OrderService(new DiscountService(), new PaymentService());
        var order = orderService.PlaceOrder(cart, 0m);

        Assert.That(order.TotalBeforeDiscount, Is.EqualTo(500m));
        Assert.That(cart.IsEmpty(), Is.True);
    }

    [Test]
    public void FullOrderProcess_ProductStockShouldDecreaseByOrderedQuantity()
    {
        var product = new Product(1, "Tablet", 500m, 10);
        var cart = new Cart();
        cart.AddProduct(product, 3);

        var orderService = new OrderService(new DiscountService(), new PaymentService());
        orderService.PlaceOrder(cart, 0m);

        Assert.That(product.Stock, Is.EqualTo(7));
    }
}
