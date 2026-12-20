namespace AracKiralama.Entities
{
    public class Kiralama : BaseEntity
    {
        public int AracId { get; set; }
        public Arac? Arac { get; set; }

        public int MusteriId { get; set; }
        public Musteri? Musteri { get; set; }

        public DateTime BaslangicTarihi { get; set; }
        public DateTime BitisTarihi { get; set; }
        public DateTime? TeslimTarihi { get; set; }
        public decimal GunlukUcret { get; set; }
        public decimal ToplamTutar { get; set; }
        public KiralamaDurum Durum { get; set; } = KiralamaDurum.Aktif;
        public string? Notlar { get; set; }
    }
}
