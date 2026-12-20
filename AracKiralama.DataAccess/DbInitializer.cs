using AracKiralama.Entities;
using Microsoft.EntityFrameworkCore;

namespace AracKiralama.DataAccess
{
    public static class DbInitializer
    {
        public static void Hazirla(AppDbContext context)
        {
            context.Database.Migrate();

            if (!context.Kategoriler.Any())
            {
                var kategoriler = new List<Kategori>
                {
                    new() { Ad = "Ekonomik", Aciklama = "Şehir içi kullanıma uygun düşük yakıtlı araçlar" },
                    new() { Ad = "Sedan", Aciklama = "Konforlu orta sınıf binek araçlar" },
                    new() { Ad = "SUV", Aciklama = "Geniş iç hacimli ve yüksek sürüşlü araçlar" },
                    new() { Ad = "Ticari", Aciklama = "Yük ve ekip taşımacılığına uygun araçlar" }
                };
                context.Kategoriler.AddRange(kategoriler);
                context.SaveChanges();
            }

            if (!context.Araclar.Any())
            {
                var katList = context.Kategoriler.ToList();
                int ekoId = katList.First(k => k.Ad == "Ekonomik").Id;
                int sedanId = katList.First(k => k.Ad == "Sedan").Id;
                int suvId = katList.First(k => k.Ad == "SUV").Id;

                var araclar = new List<Arac>
                {
                    new()
                    {
                        Plaka = "34 ABC 101",
                        Marka = "Renault",
                        Model = "Clio",
                        Yil = 2024,
                        Renk = "Beyaz",
                        YakitTuru = "Benzin",
                        VitesTuru = "Otomatik",
                        Kilometre = 18500,
                        GunlukUcret = 1450m,
                        Durum = AracDurum.Musait,
                        KategoriId = ekoId
                    },
                    new()
                    {
                        Plaka = "34 KLM 205",
                        Marka = "Toyota",
                        Model = "Corolla",
                        Yil = 2025,
                        Renk = "Gri",
                        YakitTuru = "Hibrit",
                        VitesTuru = "Otomatik",
                        Kilometre = 9200,
                        GunlukUcret = 2100m,
                        Durum = AracDurum.Musait,
                        KategoriId = sedanId
                    },
                    new()
                    {
                        Plaka = "06 XYZ 412",
                        Marka = "Dacia",
                        Model = "Duster",
                        Yil = 2023,
                        Renk = "Siyah",
                        YakitTuru = "Dizel",
                        VitesTuru = "Manuel",
                        Kilometre = 41000,
                        GunlukUcret = 1950m,
                        Durum = AracDurum.Musait,
                        KategoriId = suvId
                    }
                };
                context.Araclar.AddRange(araclar);
                context.SaveChanges();
            }

            if (!context.Musteriler.Any())
            {
                var musteriler = new List<Musteri>
                {
                    new()
                    {
                        Ad = "Ahmet",
                        Soyad = "Yılmaz",
                        TcKimlikNo = "12345678901",
                        Telefon = "0532 111 22 33",
                        Eposta = "ahmet.yilmaz@ornek.com",
                        EhliyetNo = "B-458912",
                        Adres = "Kadıköy / İstanbul"
                    },
                    new()
                    {
                        Ad = "Zeynep",
                        Soyad = "Demir",
                        TcKimlikNo = "23456789012",
                        Telefon = "0544 222 33 44",
                        Eposta = "zeynep.demir@ornek.com",
                        EhliyetNo = "B-781234",
                        Adres = "Beşiktaş / İstanbul"
                    }
                };
                context.Musteriler.AddRange(musteriler);
                context.SaveChanges();
            }
        }
    }
}
