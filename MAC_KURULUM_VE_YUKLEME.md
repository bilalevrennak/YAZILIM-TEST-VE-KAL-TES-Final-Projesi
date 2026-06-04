# MacBook Üzerinde Çalıştırma ve GitHub'a Yükleme

## 1. .NET kontrolü

Terminal açıp şu komutu yaz:

```bash
dotnet --version
```

Eğer sürüm numarası geliyorsa .NET kurulu demektir.

Eğer `command not found: dotnet` hatası gelirse .NET 8 SDK kurulmalıdır.

## 2. Projeyi test etme

ZIP dosyasını açtıktan sonra klasöre gir:

```bash
cd YAZILIM-TEST-VE-KAL-TES-Final-Projesi
```

Testleri çalıştır:

```bash
dotnet test Tests/ECommerceApp.Tests.csproj
```

Bazı testlerin fail olması beklenir. Çünkü projede bilerek bug bırakıldı.

## 3. GitHub'a yükleme

GitHub'da yeni repo oluştur:

```text
YAZILIM-TEST-VE-KAL-TES-Final-Projesi
```

Sonra terminalde proje klasöründe:

```bash
git init
git add .
git commit -m "Yazılım Test ve Kalitesi Final Projesi"
git branch -M main
git remote add origin https://github.com/bilalevrennak/YAZILIM-TEST-VE-KAL-TES-Final-Projesi.git
git push -u origin main
```

Eğer repo adını farklı açarsan `git remote add origin` satırındaki linki kendi repo linkinle değiştir.
