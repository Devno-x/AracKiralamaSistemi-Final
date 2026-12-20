# Araç Kiralama Sistemi

Bilgisayar Programcılığı bölümü Nesneye Dayalı Programlama II ve Görsel Programlama ve Uygulamaları II dersleri final projesi.

C# Windows Forms arayüzü, Entity Framework Core ve SQL Server ile geliştirilmiş katmanlı bir araç kiralama otomasyonu.

## Öğrenci Bilgileri

- **Öğrenci No:** 250757105
- **Ad Soyad:** İbrahim Kalafat
- **Bölüm:** Bilgisayar Programcılığı

## Katmanlar

| Proje | Sorumluluk |
| --- | --- |
| `AracKiralama.Entities` | Varlık sınıfları: `BaseEntity`, `Kategori`, `Arac`, `Musteri`, `Kiralama`, `BakimKaydi` ve enumlar |
| `AracKiralama.DataAccess` | `AppDbContext`, generic `IRepository<T>` / `Repository<T>`, özel repository'ler, migration'lar ve başlangıç verileri |
| `AracKiralama.Business` | İş kuralları ve doğrulamalar: araç, müşteri, kiralama, bakım ve kategori servisleri |
| `AracKiralama.UI` | Windows Forms ekranları: genel bakış, araç yönetimi, müşteri yönetimi, kiralama işlemleri ve bakım kayıtları |

## Özellikler

- Araç, müşteri, kiralama ve bakım kayıtları için ekleme, güncelleme, silme ve listeleme
- Araçlara resim yükleme ve görüntüleme (`Arac.Resim`, `PictureBox`)
- Günlük ücret ve gün sayısına göre kiralama tutarı hesaplama
- Kiralama ve bakım durumlarına göre araç durumunu otomatik güncelleme
- Entity Framework Core migration ile veritabanı oluşturma ve örnek veri yükleme

## Kurulum ve Çalıştırma

1. Bilgisayarınızda SQL Server veya SQL Server Express LocalDB kurulu olmalıdır.
2. Çözümü Visual Studio ile açın (`AracKiralama.slnx`).
3. `AracKiralama.UI` projesini başlangıç projesi olarak ayarlayın.
4. `F5` ile çalıştırın. Veritabanı ilk açılışta otomatik oluşturulur ve örnek veriler yüklenir.

Bağlantı dizesi `AracKiralama.DataAccess/AppDbContext.cs` içinde tanımlıdır:

```
Server=(localdb)\MSSQLLocalDB;Database=AracKiralamaDb;Trusted_Connection=True;TrustServerCertificate=True;
```

## Formları Tasarlayıcıda Açma

Her form iki dosyaya ayrılmıştır: görünüm `*.Designer.cs`, olay ve iş mantığı `*.cs` dosyasında bulunur. Visual Studio'da formu seçip `Shift+F7` ile tasarım yüzeyini açabilir, kontrolleri sürükleyip boyutlandırabilirsiniz.
