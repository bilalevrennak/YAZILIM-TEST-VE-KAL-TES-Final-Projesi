namespace ECommerceApp.Core;

public class PaymentService
{
    public bool Pay(decimal amount)
    {
        // BUG-005:
        // Doğru davranış: amount > 0 olmalıdır.
        // Bilerek bırakılan hata: 0 TL ödeme kabul ediliyor.
        return amount >= 0;
    }
}
