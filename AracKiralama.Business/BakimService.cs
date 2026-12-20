using AracKiralama.DataAccess;
using AracKiralama.Entities;

namespace AracKiralama.Business
{
    public class BakimService
    {
        private readonly BakimRepository _bakimRepo;
        private readonly AracRepository _aracRepo;

        public BakimService(AppDbContext context)
        {
            _bakimRepo = new BakimRepository(context);
            _aracRepo = new AracRepository(context);
        }

        public List<BakimKaydi> TumunuGetir() => _bakimRepo.GetirAraclarla();

        public void BakimEkle(BakimKaydi kayit)
        {
            if (kayit.AracId <= 0)
                throw new ArgumentException("Lütfen bir araç seçiniz.");
            if (string.IsNullOrWhiteSpace(kayit.Aciklama))
                throw new ArgumentException("Bakım açıklaması zorunludur.");
            if (string.IsNullOrWhiteSpace(kayit.ServisAdi))
                throw new ArgumentException("Servis adı zorunludur.");
            if (kayit.Maliyet < 0)
                throw new ArgumentException("Maliyet negatif olamaz.");

            var arac = _aracRepo.GetById(kayit.AracId)
                ?? throw new InvalidOperationException("Seçilen araç bulunamadı.");

            if (!kayit.Tamamlandi && arac.Durum == AracDurum.Kirada)
                throw new InvalidOperationException("Kiradaki araç devam eden bakıma alınamaz.");

            _bakimRepo.Add(kayit);

            if (!kayit.Tamamlandi)
            {
                arac.Durum = AracDurum.Bakimda;
                _aracRepo.Update(arac);
            }
        }

        public void BakimiTamamla(int bakimId)
        {
            var kayit = _bakimRepo.GetById(bakimId)
                ?? throw new InvalidOperationException("Bakım kaydı bulunamadı.");

            kayit.Tamamlandi = true;
            _bakimRepo.Update(kayit);

            var arac = _aracRepo.GetById(kayit.AracId);
            if (arac != null && arac.Durum == AracDurum.Bakimda)
            {
                arac.Durum = AracDurum.Musait;
                _aracRepo.Update(arac);
            }
        }

        public void Sil(int bakimId)
        {
            var kayit = _bakimRepo.GetById(bakimId)
                ?? throw new InvalidOperationException("Silinecek bakım kaydı bulunamadı.");
            _bakimRepo.Delete(kayit);
        }
    }
}
