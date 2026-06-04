namespace ECommerceApp.Core;

public class Product
{
    public int Id { get; }
    public string Name { get; }
    public decimal Price { get; }
    public int Stock { get; private set; }

    public Product(int id, string name, decimal price, int stock)
    {
        if (id <= 0)
            throw new ArgumentException("Product id must be greater than zero.", nameof(id));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name cannot be empty.", nameof(name));

        if (price <= 0)
            throw new ArgumentException("Product price must be greater than zero.", nameof(price));

        // BUG-001:
        // Doğru davranış: stock < 0 ise ArgumentException fırlatılmalıdır.
        // Bilerek bırakılan hata: negatif stok kabul ediliyor.
        Id = id;
        Name = name;
        Price = price;
        Stock = stock;
    }

    public bool HasEnoughStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));

        // BUG-002:
        // Doğru davranış: return Stock >= quantity;
        // Bilerek bırakılan hata: stok 0 veya daha büyükse her miktar kabul ediliyor.
        return Stock >= 0;
    }

    public void DecreaseStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));

        if (!HasEnoughStock(quantity))
            throw new InvalidOperationException("Not enough stock.");

        Stock -= quantity;
    }
}
