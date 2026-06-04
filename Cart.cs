namespace ECommerceApp.Core;

public class Cart
{
    private readonly List<CartItem> _items = new();

    public IReadOnlyList<CartItem> Items => _items.AsReadOnly();

    public void AddProduct(Product product, int quantity)
    {
        if (product is null)
            throw new ArgumentNullException(nameof(product));

        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));

        var existingItem = _items.FirstOrDefault(item => item.Product.Id == product.Id);

        if (existingItem is null)
        {
            _items.Add(new CartItem(product, quantity));
        }
        else
        {
            existingItem.Quantity += quantity;
        }
    }

    public decimal GetTotal()
    {
        return _items.Sum(item => item.SubTotal);
    }

    public bool IsEmpty()
    {
        return !_items.Any();
    }

    public void Clear()
    {
        _items.Clear();
    }
}

public class CartItem
{
    public Product Product { get; }
    public int Quantity { get; set; }
    public decimal SubTotal => Product.Price * Quantity;

    public CartItem(Product product, int quantity)
    {
        Product = product;
        Quantity = quantity;
    }
}
