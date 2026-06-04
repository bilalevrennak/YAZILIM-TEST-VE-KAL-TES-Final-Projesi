# YAZILIM TEST VE KALİTESİ FINAL PROJESİ

**Öğrenci:** Bilal Evren Nak  
**Konu:** E-Ticaret Sistemi Final Test Projesi  
**Teknoloji:** C# / .NET 8 / NUnit  
**Teslim:** GitHub repo linki + rapor  

---

## 1. Proje Açıklaması

Bu proje, Yazılım Test ve Kalitesi dersi kapsamında daha önce hazırlanmış olan e-ticaret vize projesinin final sürümüdür.

Vize projesindeki temel senaryo korunmuştur:

- Kullanıcı ürün seçer
- Sepete ekler
- Sipariş verir
- Ödeme yapar

Final projesi kapsamında sisteme aşağıdaki yeni senaryolar eklenmiştir:

- Stok kontrolü
- İndirim uygulaması
- Minimum sipariş tutarı kontrolü
- Bilerek bırakılan bug'ların testlerle tespit edilmesi

---

## 2. Proje Dosya Yapısı

```text
ECommerceApp/
├── Core/
│   ├── Product.cs
│   ├── Cart.cs
│   ├── OrderService.cs
│   ├── DiscountService.cs
│   └── PaymentService.cs
│
├── Tests/
│   ├── UnitTests/
│   ├── BlackBoxTests/
│   ├── GrayBoxTests/
│   └── IntegrationTests/
│
├── Program.cs
├── ECommerceApp.csproj
├── TEST_CASES.md
├── BUG_REPORT.md
└── REPORT.md
```

---

## 3. STLC Süreci

### 3.1 Requirement / Gereksinim

Sistem için belirlenen gereksinimler:

1. Ürün adı boş olamaz.
2. Ürün fiyatı 0 veya negatif olamaz.
3. Stok miktarı negatif olamaz.
4. Sepete 0 veya negatif miktarda ürün eklenemez.
5. Aynı ürün sepete tekrar eklenirse miktar artmalıdır.
6. Sepet toplamı doğru hesaplanmalıdır.
7. Boş sepetle sipariş verilememelidir.
8. Stokta olmayan ürün sipariş edilememelidir.
9. Stoktan fazla sipariş verilememelidir.
10. Minimum sipariş tutarı 100 TL olmalıdır.
11. İndirim oranı 0 ile 1 arasında olmalıdır.
12. İndirim doğru hesaplanmalıdır.
13. 0 TL ödeme kabul edilmemelidir.
14. Başarılı sipariş sonrası stok azalmalıdır.
15. Başarılı sipariş sonrası sepet temizlenmelidir.

### 3.2 Test Plan

Testler NUnit kullanılarak hazırlanmıştır.

Uygulanan test türleri:

- Unit Test / White Box
- Black Box Test
- Gray Box Test
- Integration Test

Test hedefleri:

- İş kurallarını doğrulamak
- Sınır değerleri kontrol etmek
- Geçerli ve geçersiz girişleri ayırmak
- Bilerek bırakılan bug'ları yakalamak
- Vize projesindeki yapıyı final isterlerine göre genişletmek

### 3.3 Test Design

Test case tasarımında iki ana teknik kullanılmıştır.

#### Equivalence Partitioning

Girdi değerleri geçerli ve geçersiz sınıflara ayrılmıştır.

Örnekler:

- Geçerli fiyat: 1 TL ve üzeri
- Geçersiz fiyat: 0 ve negatif değerler
- Geçerli adet: 1 ve üzeri
- Geçersiz adet: 0 ve negatif değerler
- Geçerli indirim: 0 ile 1 arası
- Geçersiz indirim: negatif değerler ve 1'den büyük değerler

#### Boundary Value Analysis

Sınır değerler test edilmiştir.

Örnekler:

- Ürün fiyatı: 0 ve 1
- Adet: 0 ve 1
- Stok: 0, 1 ve stoktan fazla değer
- Minimum sipariş tutarı: 99, 100 ve 101
- İndirim oranı: -0.10, 0, 1 ve 1.1

### 3.4 Test Execution

Testler aşağıdaki komutla çalıştırılır:

```bash
dotnet test Tests/ECommerceApp.Tests.csproj
```

### 3.5 Test Result & Reporting

Testlerin bir kısmı bilerek fail olacak şekilde tasarlanmıştır.  
Bu durum proje gereksinimiyle uyumludur çünkü sistem içinde bilerek bug bırakılması ve testlerle tespit edilmesi istenmiştir.

---

## 4. Test Türleri

### 4.1 Unit Test / White Box

Kodun iç yapısı bilindiği için sınıfların metotları doğrudan test edilmiştir.

Test edilen sınıflar:

- Product
- DiscountService
- PaymentService

### 4.2 Black Box Test

Sınıfın iç koduna odaklanmadan giriş ve çıkış davranışı test edilmiştir.

Test edilen sınıf:

- Cart

### 4.3 Gray Box Test

Sistemin bazı iç kuralları bilinerek sipariş davranışı test edilmiştir.

Test edilen sınıf:

- OrderService

### 4.4 Integration Test

Birden fazla sınıfın birlikte çalışması test edilmiştir.

Test edilen akış:

- Product
- Cart
- DiscountService
- PaymentService
- OrderService

---

## 5. Test Summary

| Durum | Sayı |
|---|---:|
| Total Test Case | 32 |
| Expected Passed | 21 |
| Expected Failed | 11 |

---

## 6. Failed Tests ve Nedenleri

| Failed Test | Neden |
|---|---|
| Constructor_NegativeStock_ShouldThrowArgumentException | Negatif stok kabul ediliyor |
| HasEnoughStock_QuantityGreaterThanStock_ShouldReturnFalse | Stok kontrolü quantity ile karşılaştırılmıyor |
| ApplyDiscount_TenPercent_ShouldReturnNinety | İndirim iki kere uygulanıyor |
| ApplyDiscount_HundredPercent_ShouldReturnZero | %100 indirimde sonuç hatalı hesaplanıyor |
| ApplyDiscount_NegativeDiscount_ShouldThrowArgumentException | Negatif indirim oranı kabul ediliyor |
| Pay_ZeroAmount_ShouldReturnFalse | 0 TL ödeme kabul ediliyor |
| PlaceOrder_EmptyCart_ShouldThrowInvalidOperationException | Boş sepet kontrolü yok |
| PlaceOrder_ZeroStockProduct_ShouldThrowInvalidOperationException | Stok kontrolü hatalı |
| PlaceOrder_DiscountedTotalBelowMinimum_ShouldThrowInvalidOperationException | Minimum sipariş kontrolü indirim sonrası yapılmıyor |
| FullOrderProcess_QuantityGreaterThanStock_ShouldFail | Stoktan fazla siparişe izin veriliyor |
| FullOrderProcess_WithDiscount_ShouldCalculateCorrectTotalAfterDiscount | İndirim hesaplaması hatalı |

---

## 7. Bug Listesi

| Bug No | Açıklama | Dosya | Risk |
|---|---|---|---|
| BUG-001 | Negatif stok kabul ediliyor | Product.cs | Orta |
| BUG-002 | Stoktan fazla sipariş kontrol edilmiyor | Product.cs | Yüksek |
| BUG-003 | Negatif indirim kabul ediliyor | DiscountService.cs | Orta |
| BUG-004 | İndirim iki kere uygulanıyor | DiscountService.cs | Yüksek |
| BUG-005 | 0 TL ödeme kabul ediliyor | PaymentService.cs | Orta |
| BUG-006 | Boş sepet kontrolü yok | OrderService.cs | Yüksek |
| BUG-007 | Minimum sipariş kontrolü indirim sonrası yapılmıyor | OrderService.cs | Orta |

---

## 8. Hata Kavramları

### Error

Error, geliştiricinin yaptığı insan kaynaklı hatadır.

Örnek:  
Geliştirici stok kontrolünü yazarken `Stock >= quantity` yerine yanlışlıkla `Stock >= 0` mantığını kullanmıştır.

### Fault

Fault, kod içindeki hatalı bölümdür.

Örnek:  
`Product.cs` içinde bulunan `return Stock >= 0;` satırı fault örneğidir.

### Failure

Failure, sistemin çalışma sırasında beklenen davranışı göstermemesidir.

Örnek:  
Stokta 1 ürün varken 2 ürün sipariş edilmesine izin verilmesi failure örneğidir.

### Defect / Bug

Defect veya bug, yazılımın gereksinime aykırı davranmasına neden olan kusurdur.

Örnek:  
%10 indirim uygulanması gerekirken sistemin %20 indirim uygulaması bug örneğidir.

---

## 9. Test Stratejileri

### Agile Testing

Agile Testing, testlerin geliştirme süreciyle birlikte ilerlemesidir.  
Bu projede stok, indirim ve minimum sipariş özellikleri eklendikçe ilgili testler hazırlanmıştır.

### Risk-Based Testing

Risk-Based Testing, en riskli alanlara öncelik verilmesidir.  
Bu projede stok kontrolü, ödeme, indirim hesaplama ve minimum sipariş kontrolü yüksek riskli alanlar olarak değerlendirilmiştir.

### Regression Testing

Regression Testing, yeni eklenen özelliklerin eski çalışan özellikleri bozup bozmadığını kontrol eder.  
Bu projede final özellikleri eklendikten sonra ürün, sepet ve sipariş akışları tekrar test edilmiştir.

---

## 10. Sonuç

Bu final projesinde vize projesindeki e-ticaret sistemi genişletilmiş ve test kapsamı artırılmıştır.

Toplam 32 test case hazırlanmıştır.  
Unit, Black Box, Gray Box ve Integration testleri uygulanmıştır.  
Equivalence Partitioning ve Boundary Value Analysis teknikleri kullanılmıştır.  
Sistem içine bilerek bırakılan bug'lar testlerle tespit edilmiştir.
