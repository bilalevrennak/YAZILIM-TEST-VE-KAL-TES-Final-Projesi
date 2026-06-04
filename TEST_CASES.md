# Test Case Listesi

Bu dosya Yazılım Test ve Kalitesi final projesinde kullanılan test case'leri içerir.

| No | Test Case | Test Türü | Teknik | Beklenen Durum |
|---:|---|---|---|---|
| 1 | Constructor_ValidProduct_ShouldCreateProduct | Unit / White Box | EP | Pass |
| 2 | Constructor_ZeroId_ShouldThrowArgumentException | Unit / White Box | BVA | Pass |
| 3 | Constructor_EmptyName_ShouldThrowArgumentException | Unit / White Box | EP | Pass |
| 4 | Constructor_ZeroPrice_ShouldThrowArgumentException | Unit / White Box | BVA | Pass |
| 5 | Constructor_NegativeStock_ShouldThrowArgumentException | Unit / White Box | EP | Fail |
| 6 | HasEnoughStock_QuantityLessThanStock_ShouldReturnTrue | Unit / White Box | EP | Pass |
| 7 | HasEnoughStock_QuantityGreaterThanStock_ShouldReturnFalse | Unit / White Box | BVA | Fail |
| 8 | DecreaseStock_ValidQuantity_ShouldDecreaseStock | Unit / White Box | EP | Pass |
| 9 | ApplyDiscount_ZeroDiscount_ShouldReturnSameAmount | Unit / White Box | BVA | Pass |
| 10 | ApplyDiscount_TenPercent_ShouldReturnNinety | Unit / White Box | EP | Fail |
| 11 | ApplyDiscount_HundredPercent_ShouldReturnZero | Unit / White Box | BVA | Fail |
| 12 | ApplyDiscount_DiscountGreaterThanOne_ShouldThrowArgumentException | Unit / White Box | BVA | Pass |
| 13 | ApplyDiscount_NegativeDiscount_ShouldThrowArgumentException | Unit / White Box | BVA | Fail |
| 14 | Pay_PositiveAmount_ShouldReturnTrue | Unit / White Box | EP | Pass |
| 15 | Pay_ZeroAmount_ShouldReturnFalse | Unit / White Box | BVA | Fail |
| 16 | Pay_NegativeAmount_ShouldReturnFalse | Unit / White Box | EP | Pass |
| 17 | AddProduct_ValidQuantity_ShouldIncreaseCartTotal | Black Box | EP | Pass |
| 18 | AddProduct_SameProductTwice_ShouldIncreaseQuantity | Black Box | EP | Pass |
| 19 | AddProduct_ZeroQuantity_ShouldThrowArgumentException | Black Box | BVA | Pass |
| 20 | AddProduct_NegativeQuantity_ShouldThrowArgumentException | Black Box | EP | Pass |
| 21 | GetTotal_EmptyCart_ShouldReturnZero | Black Box | BVA | Pass |
| 22 | Clear_FilledCart_ShouldMakeCartEmpty | Black Box | EP | Pass |
| 23 | PlaceOrder_TotalBelowMinimum_ShouldThrowInvalidOperationException | Gray Box | BVA | Pass |
| 24 | PlaceOrder_TotalEqualMinimum_ShouldCreatePaidOrder | Gray Box | BVA | Pass |
| 25 | PlaceOrder_EmptyCart_ShouldThrowInvalidOperationException | Gray Box | BVA | Fail |
| 26 | PlaceOrder_ZeroStockProduct_ShouldThrowInvalidOperationException | Gray Box | BVA | Fail |
| 27 | PlaceOrder_DiscountedTotalBelowMinimum_ShouldThrowInvalidOperationException | Gray Box | BVA | Fail |
| 28 | FullOrderProcess_ValidCart_ShouldCompleteOrderDecreaseStockAndClearCart | Integration | EP | Pass |
| 29 | FullOrderProcess_QuantityGreaterThanStock_ShouldFail | Integration | BVA | Fail |
| 30 | FullOrderProcess_WithDiscount_ShouldCalculateCorrectTotalAfterDiscount | Integration | EP | Fail |
| 31 | FullOrderProcess_MultipleProducts_ShouldCalculateTotalAndClearCart | Integration | EP | Pass |
| 32 | FullOrderProcess_ProductStockShouldDecreaseByOrderedQuantity | Integration | EP | Pass |

## EP ve Boundary Örnekleri

### Equivalence Partitioning

- Geçerli ürün fiyatı: 1 TL ve üzeri
- Geçersiz ürün fiyatı: 0 ve negatif değerler
- Geçerli adet: 1 ve üzeri
- Geçersiz adet: 0 ve negatif değerler
- Geçerli indirim: 0 ile 1 arası
- Geçersiz indirim: negatif değerler ve 1 üstü değerler

### Boundary Value Analysis

- Ürün fiyatı: 0, 1
- Ürün adedi: 0, 1
- Stok: 0, 1, stoktan fazla değer
- Minimum sipariş: 99, 100, 101
- İndirim oranı: -0.10, 0, 1, 1.1
