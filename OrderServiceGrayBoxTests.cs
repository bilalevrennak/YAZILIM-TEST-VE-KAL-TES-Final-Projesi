using ECommerceApp.Core;
using NUnit.Framework;

namespace ECommerceApp.Tests.GrayBoxTests;

[TestFixture]
public class OrderServiceGrayBoxTests
{
    [Test]
    public void PlaceOrder_TotalBelowMinimum_ShouldThrowInvalidOperationException()
    {
        var cart = new Cart();
        var product = new Product(1, "Pen", 50m, 10);
        cart.AddProduct(product, 1);

        var service = new OrderService(new DiscountService(), new PaymentService());

        Assert.Throws<InvalidOperationException>(() => service.PlaceOrder(cart));
    }

    [Test]
    public void PlaceOrder_TotalEqualMinimum_ShouldCreatePaidOrder()
    {
        var cart = new Cart();
        var product = new Product(1, "Book", 100m, 10);
        cart.AddProduct(product, 1);

        var service = new OrderService(new DiscountService(), new PaymentService());

        var order = service.PlaceOrder(cart);

        Assert.That(order.IsPaid, Is.True);
        Assert.That(order.TotalBeforeDiscount, Is.EqualTo(100m));
    }

    [Test]
    public void PlaceOrder_EmptyCart_ShouldThrowInvalidOperationException()
    {
        // Expected: Fail
        // BUG-006: Boş sepet kontrolü yapılmıyor.
        var cart = new Cart();
        var service = new OrderService(new DiscountService(), new PaymentService());

        Assert.Throws<InvalidOperationException>(() => service.PlaceOrder(cart));
    }

    [Test]
    public void PlaceOrder_ZeroStockProduct_ShouldThrowInvalidOperationException()
    {
        // Expected: Fail
        // BUG-002: Stok 0 olsa bile HasEnoughStock true dönebiliyor.
        var cart = new Cart();
        var product = new Product(1, "Monitor", 500m, 0);
        cart.AddProduct(product, 1);

        var service = new OrderService(new DiscountService(), new PaymentService());

        Assert.Throws<InvalidOperationException>(() => service.PlaceOrder(cart));
    }

    [Test]
    public void PlaceOrder_DiscountedTotalBelowMinimum_ShouldThrowInvalidOperationException()
    {
        // Expected: Fail
        // BUG-007: Minimum sipariş kontrolü indirim sonrası tutar yerine indirimsiz total üzerinden yapılıyor.
        var cart = new Cart();
        var product = new Product(1, "Bag", 120m, 5);
        cart.AddProduct(product, 1);

        var service = new OrderService(new DiscountService(), new PaymentService());

        Assert.Throws<InvalidOperationException>(() => service.PlaceOrder(cart, 0.20m));
    }
}
