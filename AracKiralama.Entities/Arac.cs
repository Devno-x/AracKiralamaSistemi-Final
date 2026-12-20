namespace AracKiralama.Entities
{
    public class Arac : BaseEntity
    {
        public string Plaka { get; set; } = string.Empty;
        public string Marka { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Yil { get; set; }
        public string Renk { get; set; } = string.Empty;
        public string YakitTuru { get; set; } = "Benzin";
        public string VitesTuru { get; set; } = "Otomatik";
        public int Kilometre { get; set; }
        public decimal GunlukUcret { get; set; }
        public AracDurum Durum { get; set; } = AracDurum.Musait;
        public byte[]? Resim { get; set; }

        public int KategoriId { get; set; }
        public Kategori? Kategori { get; set; }

        public ICollection<Kiralama> Kiralamalar { get; set; } = new List<Kiralama>();
        public ICollection<BakimKaydi> BakimKayitlari { get; set; } = new List<BakimKaydi>();

        public string TamAd => $"{Marka} {Model} ({Plaka})";
    }
}
