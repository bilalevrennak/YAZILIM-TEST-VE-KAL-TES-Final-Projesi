using ECommerceApp.Core;

var product = new Product(1, "Keyboard", 250m, 5);
var cart = new Cart();
cart.AddProduct(product, 1);

var orderService = new OrderService(new DiscountService(), new PaymentService());
var order = orderService.PlaceOrder(cart, 0.10m);

Console.WriteLine($"Order completed: {order.IsPaid}");
Console.WriteLine($"Total before discount: {order.TotalBeforeDiscount}");
Console.WriteLine($"Total after discount: {order.TotalAfterDiscount}");
