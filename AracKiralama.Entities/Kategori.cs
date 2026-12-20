namespace AracKiralama.Entities
{
    public class Kategori : BaseEntity
    {
        public string Ad { get; set; } = string.Empty;
        public string? Aciklama { get; set; }

        public ICollection<Arac> Araclar { get; set; } = new List<Arac>();

        public override string ToString() => Ad;
    }
}
