namespace AracKiralama.Entities
{
    public class Musteri : BaseEntity
    {
        public string Ad { get; set; } = string.Empty;
        public string Soyad { get; set; } = string.Empty;
        public string TcKimlikNo { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public string? Eposta { get; set; }
        public string EhliyetNo { get; set; } = string.Empty;
        public string? Adres { get; set; }

        public ICollection<Kiralama> Kiralamalar { get; set; } = new List<Kiralama>();

        public string AdSoyad => $"{Ad} {Soyad}";
    }
}
