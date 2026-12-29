# Gölge Oyunu

C# Windows Forms ile yazılmış bir kaçış oyunu. Oyuncunun düşmanı, kendisinin yaklaşık 10 saniye önceki hareketleridir.

## Özellikler

- Kullanıcı kaydı ve girişi (SQLite)
- İki seviye: 30 saniyede 1 gölge, 60 saniyede 5 gölge
- Puan sistemi: her altın +10, her saniye +1
- Duvarlar ve çarpışma tespiti: karakterlerde daire, duvarlarda dikdörtgen yöntemi
- Hız seçimi ve çarpışma alanlarını gösterme ayarı
- Pencere büyütülünce oyun alanı orantılı büyür
- Oyunu durdurma ve devam ettirme (buton veya Boşluk tuşu)
- Son 10 skor için tablo ve çizgi grafik
- Son oyunu dosyadan okuyup tekrar izleme

## Formlar

| Form | Görevi |
|---|---|
| GirisForm | Kayıt ve giriş |
| MenuForm | Menü ve oyun kuralları |
| OyunForm | Oyun |
| SonucForm | Skor tablosu ve grafik |
| TekrarForm | Son oyunun tekrarı |

## Çalıştırma

1. `GolgeOyunu.sln` dosyasını Visual Studio ile aç.
2. NuGet paketi (System.Data.SQLite.Core) ilk derlemede otomatik yüklenir.
3. F5 ile çalıştır. Veritabanı ilk açılışta kendiliğinden oluşur.

Gereksinim: .NET Framework 4.8