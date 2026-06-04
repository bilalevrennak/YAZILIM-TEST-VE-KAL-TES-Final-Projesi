# YAZILIM TEST VE KALİTESİ - Final Projesi

Bu proje, Yazılım Test ve Kalitesi dersi final projesi için hazırlanmıştır.

Proje, vize projesinde geliştirilen e-ticaret sisteminin final kapsamında genişletilmiş halidir.

## Eklenen Final Özellikleri

- Stok kontrolü
- İndirim / discount sistemi
- Minimum sipariş tutarı kontrolü
- 20+ test case
- Unit / Black Box / Gray Box / Integration testleri
- Equivalence Partitioning
- Boundary Value Analysis
- STLC raporu
- Bilerek bırakılan bug'lar

## Kullanılan Teknolojiler

- C#
- .NET 8
- NUnit
- NUnit3TestAdapter
- Microsoft.NET.Test.Sdk

## Proje Yapısı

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

## Testleri Çalıştırma

Mac veya Windows terminalinde proje klasöründe şu komut çalıştırılır:

```bash
dotnet test Tests/ECommerceApp.Tests.csproj
```

## Not

Projede bazı testlerin fail olması beklenmektedir.  
Bunun sebebi final proje isterlerinde belirtildiği gibi sistem içine bilerek bug bırakılmasıdır.

Detaylar için:

- `REPORT.md`
- `TEST_CASES.md`
- `BUG_REPORT.md`
