# Bug Raporu

Bu dosyada final projesinde bilerek bırakılan bug'lar ve bunları yakalayan testler açıklanmıştır.

## Genel Özet

Projede 32 test case bulunmaktadır.

- Beklenen geçen test sayısı: 21
- Beklenen fail test sayısı: 11
- Fail sebebi: Uygulama içine bilerek bırakılan mantıksal hatalar

---

## BUG-001: Negatif stok kabul ediliyor

**Dosya:** `Core/Product.cs`

**Hatalı davranış:**  
Product constructor negatif stok değerini kabul ediyor.

**Doğru davranış:**  
Stok değeri negatif ise `ArgumentException` fırlatılmalıdır.

**Fail olan test:**  
`Constructor_NegativeStock_ShouldThrowArgumentException`

---

## BUG-002: Stoktan fazla sipariş kontrol edilmiyor

**Dosya:** `Core/Product.cs`

**Hatalı davranış:**  
`HasEnoughStock` metodu sadece `Stock >= 0` kontrolü yapıyor.

**Doğru davranış:**  
Metot `Stock >= quantity` kontrolü yapmalıdır.

**Fail olan testler:**  

- `HasEnoughStock_QuantityGreaterThanStock_ShouldReturnFalse`
- `PlaceOrder_ZeroStockProduct_ShouldThrowInvalidOperationException`
- `FullOrderProcess_QuantityGreaterThanStock_ShouldFail`

---

## BUG-003: Negatif indirim oranı kabul ediliyor

**Dosya:** `Core/DiscountService.cs`

**Hatalı davranış:**  
Negatif indirim oranı sisteme kabul ediliyor.

**Doğru davranış:**  
İndirim oranı 0 ile 1 arasında olmalıdır.

**Fail olan test:**  
`ApplyDiscount_NegativeDiscount_ShouldThrowArgumentException`

---

## BUG-004: İndirim iki kere uygulanıyor

**Dosya:** `Core/DiscountService.cs`

**Hatalı davranış:**  
İndirim oranı iki kere çarpılıyor.

**Hatalı kod mantığı:**  
`totalAmount - (totalAmount * discountRate * 2)`

**Doğru davranış:**  
`totalAmount - (totalAmount * discountRate)`

**Fail olan testler:**  

- `ApplyDiscount_TenPercent_ShouldReturnNinety`
- `ApplyDiscount_HundredPercent_ShouldReturnZero`
- `FullOrderProcess_WithDiscount_ShouldCalculateCorrectTotalAfterDiscount`

---

## BUG-005: 0 TL ödeme kabul ediliyor

**Dosya:** `Core/PaymentService.cs`

**Hatalı davranış:**  
0 TL ödeme başarılı kabul ediliyor.

**Doğru davranış:**  
Ödeme tutarı 0'dan büyük olmalıdır.

**Fail olan test:**  
`Pay_ZeroAmount_ShouldReturnFalse`

---

## BUG-006: Boş sepet kontrolü yok

**Dosya:** `Core/OrderService.cs`

**Hatalı davranış:**  
Boş sepet ile sipariş verilebiliyor.

**Doğru davranış:**  
Boş sepet için `InvalidOperationException` fırlatılmalıdır.

**Fail olan test:**  
`PlaceOrder_EmptyCart_ShouldThrowInvalidOperationException`

---

## BUG-007: Minimum sipariş kontrolü indirim sonrası yapılmıyor

**Dosya:** `Core/OrderService.cs`

**Hatalı davranış:**  
Minimum sipariş tutarı indirimsiz toplam üzerinden kontrol ediliyor.

**Doğru davranış:**  
Minimum sipariş tutarı indirim sonrası tutar üzerinden kontrol edilmelidir.

**Fail olan test:**  
`PlaceOrder_DiscountedTotalBelowMinimum_ShouldThrowInvalidOperationException`
