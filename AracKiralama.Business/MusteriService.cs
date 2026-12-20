using AracKiralama.DataAccess;
using AracKiralama.Entities;

namespace AracKiralama.Business
{
    public class MusteriService
    {
        private readonly IRepository<Musteri> _musteriRepo;

        public MusteriService(AppDbContext context)
        {
            _musteriRepo = new Repository<Musteri>(context);
        }

        public List<Musteri> TumunuGetir() =>
            _musteriRepo.GetAll().OrderBy(m => m.Ad).ThenBy(m => m.Soyad).ToList();

        public Musteri? IdIleGetir(int id) => _musteriRepo.GetById(id);

        public void Ekle(Musteri musteri)
        {
            Dogrula(musteri);

            if (_musteriRepo.Find(m => m.TcKimlikNo == musteri.TcKimlikNo.Trim()).Any())
                throw new InvalidOperationException("Bu T.C. Kimlik Numarası ile kayıtlı müşteri zaten mevcut.");

            musteri.TcKimlikNo = musteri.TcKimlikNo.Trim();
            _musteriRepo.Add(musteri);
        }

        public void Guncelle(Musteri musteri)
        {
            Dogrula(musteri);

            if (_musteriRepo.Find(m => m.TcKimlikNo == musteri.TcKimlikNo.Trim() && m.Id != musteri.Id).Any())
                throw new InvalidOperationException("Bu T.C. Kimlik Numarası başka bir müşteriye ait.");

            musteri.TcKimlikNo = musteri.TcKimlikNo.Trim();
            _musteriRepo.Update(musteri);
        }

        public void Sil(int id)
        {
            var musteri = _musteriRepo.GetById(id)
                ?? throw new InvalidOperationException("Silinecek müşteri bulunamadı.");
            _musteriRepo.Delete(musteri);
        }

        private static void Dogrula(Musteri musteri)
        {
            if (string.IsNullOrWhiteSpace(musteri.Ad) || string.IsNullOrWhiteSpace(musteri.Soyad))
                throw new ArgumentException("Ad ve soyad alanları zorunludur.");

            var tc = musteri.TcKimlikNo?.Trim() ?? string.Empty;
            if (tc.Length != 11 || !tc.All(char.IsDigit))
                throw new ArgumentException("T.C. Kimlik Numarası 11 haneli rakamlardan oluşmalıdır.");

            if (string.IsNullOrWhiteSpace(musteri.Telefon))
                throw new ArgumentException("Telefon numarası zorunludur.");
            if (string.IsNullOrWhiteSpace(musteri.EhliyetNo))
                throw new ArgumentException("Ehliyet numarası zorunludur.");
        }
    }
}
