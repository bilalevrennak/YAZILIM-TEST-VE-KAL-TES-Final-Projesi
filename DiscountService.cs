namespace ECommerceApp.Core;

public class DiscountService
{
    public decimal ApplyDiscount(decimal totalAmount, decimal discountRate)
    {
        if (totalAmount < 0)
            throw new ArgumentException("Total amount cannot be negative.", nameof(totalAmount));

        // BUG-003:
        // Doğru davranış: discountRate < 0 değerleri reddedilmelidir.
        // Bilerek bırakılan hata: negatif indirim oranı kabul ediliyor.
        if (discountRate > 1)
            throw new ArgumentException("Discount rate cannot be greater than 1.", nameof(discountRate));

        // BUG-004:
        // Doğru formül: totalAmount - (totalAmount * discountRate)
        // Bilerek bırakılan hata: indirim iki kere uygulanıyor.
        return totalAmount - (totalAmount * discountRate * 2);
    }
}
