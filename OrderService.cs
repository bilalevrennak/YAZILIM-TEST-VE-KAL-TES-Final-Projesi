namespace ECommerceApp.Core;

public class OrderService
{
    private readonly DiscountService _discountService;
    private readonly PaymentService _paymentService;

    public const decimal MinimumOrderAmount = 100m;

    public OrderService(DiscountService discountService, PaymentService paymentService)
    {
        _discountService = discountService ?? throw new ArgumentNullException(nameof(discountService));
        _paymentService = paymentService ?? throw new ArgumentNullException(nameof(paymentService));
    }

    public Order PlaceOrder(Cart cart, decimal discountRate = 0)
    {
        if (cart is null)
            throw new ArgumentNullException(nameof(cart));

        // BUG-006:
        // Doğru davranış: boş sepet için InvalidOperationException fırlatılmalıdır.
        // Bilerek bırakılan hata: boş sepet kontrolü yapılmıyor.

        foreach (var item in cart.Items)
        {
            if (!item.Product.HasEnoughStock(item.Quantity))
                throw new InvalidOperationException("Not enough stock.");
        }

        var total = cart.GetTotal();
        var discountedTotal = _discountService.ApplyDiscount(total, discountRate);

        // BUG-007:
        // Doğru davranış: minimum sipariş tutarı indirim sonrası tutar üzerinden kontrol edilmelidir.
        // Bilerek bırakılan hata: minimum kontrolü indirimsiz total üzerinden yapılıyor.
        if (total < MinimumOrderAmount)
            throw new InvalidOperationException("Minimum order amount is not met.");

        if (!_paymentService.Pay(discountedTotal))
            throw new InvalidOperationException("Payment failed.");

        foreach (var item in cart.Items)
        {
            item.Product.DecreaseStock(item.Quantity);
        }

        var order = new Order(Guid.NewGuid(), cart.Items.ToList(), total, discountedTotal, true);
        cart.Clear();

        return order;
    }
}

public class Order
{
    public Guid Id { get; }
    public IReadOnlyList<CartItem> Items { get; }
    public decimal TotalBeforeDiscount { get; }
    public decimal TotalAfterDiscount { get; }
    public bool IsPaid { get; }

    public Order(Guid id, IReadOnlyList<CartItem> items, decimal totalBeforeDiscount, decimal totalAfterDiscount, bool isPaid)
    {
        Id = id;
        Items = items;
        TotalBeforeDiscount = totalBeforeDiscount;
        TotalAfterDiscount = totalAfterDiscount;
        IsPaid = isPaid;
    }
}
