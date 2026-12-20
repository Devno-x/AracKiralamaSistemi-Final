namespace AracKiralama.Entities
{
    public class BakimKaydi : BaseEntity
    {
        public int AracId { get; set; }
        public Arac? Arac { get; set; }

        public DateTime BakimTarihi { get; set; } = DateTime.Today;
        public string Aciklama { get; set; } = string.Empty;
        public decimal Maliyet { get; set; }
        public string ServisAdi { get; set; } = string.Empty;
        public bool Tamamlandi { get; set; }
    }
}
