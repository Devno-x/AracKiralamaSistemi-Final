using AracKiralama.DataAccess;
using AracKiralama.Entities;

namespace AracKiralama.Business
{
    public class AracService
    {
        private readonly AracRepository _aracRepo;

        public AracService(AppDbContext context)
        {
            _aracRepo = new AracRepository(context);
        }

        public List<Arac> TumunuGetir() => _aracRepo.GetirKategorilerle();

        public List<Arac> MusaitAraclariGetir() =>
            _aracRepo.GetirKategorilerle().Where(a => a.Durum == AracDurum.Musait).ToList();

        public Arac? IdIleGetir(int id) => _aracRepo.GetById(id);

        public void Ekle(Arac arac)
        {
            Dogrula(arac);

            if (_aracRepo.PlakaVarMi(arac.Plaka))
                throw new InvalidOperationException("Bu plakaya sahip bir araç zaten kayıtlı.");

            arac.Plaka = arac.Plaka.Trim().ToUpperInvariant();
            _aracRepo.Add(arac);
        }

        public void Guncelle(Arac arac)
        {
            Dogrula(arac);

            if (_aracRepo.PlakaVarMi(arac.Plaka, arac.Id))
                throw new InvalidOperationException("Bu plaka başka bir araca tanımlı.");

            arac.Plaka = arac.Plaka.Trim().ToUpperInvariant();
            _aracRepo.Update(arac);
        }

        public void Sil(int id)
        {
            var arac = _aracRepo.GetById(id)
                ?? throw new InvalidOperationException("Silinecek araç bulunamadı.");

            if (arac.Durum == AracDurum.Kirada)
                throw new InvalidOperationException("Kirada olan bir araç silinemez.");

            _aracRepo.Delete(arac);
        }

        private static void Dogrula(Arac arac)
        {
            if (string.IsNullOrWhiteSpace(arac.Plaka))
                throw new ArgumentException("Plaka alanı boş bırakılamaz.");
            if (string.IsNullOrWhiteSpace(arac.Marka) || string.IsNullOrWhiteSpace(arac.Model))
                throw new ArgumentException("Marka ve model bilgileri zorunludur.");
            if (arac.Yil < 1990 || arac.Yil > DateTime.Now.Year + 1)
                throw new ArgumentException("Geçerli bir model yılı giriniz.");
            if (arac.GunlukUcret <= 0)
                throw new ArgumentException("Günlük kira ücreti sıfırdan büyük olmalıdır.");
            if (arac.KategoriId <= 0)
                throw new ArgumentException("Lütfen bir araç kategorisi seçiniz.");
        }
    }
}
