using AracKiralama.DataAccess;
using AracKiralama.Entities;

namespace AracKiralama.Business
{
    public class KiralamaService
    {
        private readonly KiralamaRepository _kiralamaRepo;
        private readonly AracRepository _aracRepo;

        public KiralamaService(AppDbContext context)
        {
            _kiralamaRepo = new KiralamaRepository(context);
            _aracRepo = new AracRepository(context);
        }

        public List<Kiralama> TumunuGetir() => _kiralamaRepo.GetirDetayli();

        public void KiralamaBaslat(int aracId, int musteriId, DateTime baslangic, DateTime bitis, string? notlar)
        {
            if (bitis.Date < baslangic.Date)
                throw new ArgumentException("Bitiş tarihi başlangıç tarihinden önce olamaz.");

            var arac = _aracRepo.GetById(aracId)
                ?? throw new InvalidOperationException("Seçilen araç bulunamadı.");

            if (arac.Durum != AracDurum.Musait)
                throw new InvalidOperationException("Seçilen araç şu anda kiralamaya müsait değil.");

            int gunSayisi = Math.Max(1, (bitis.Date - baslangic.Date).Days + 1);

            var kiralama = new Kiralama
            {
                AracId = aracId,
                MusteriId = musteriId,
                BaslangicTarihi = baslangic.Date,
                BitisTarihi = bitis.Date,
                GunlukUcret = arac.GunlukUcret,
                ToplamTutar = gunSayisi * arac.GunlukUcret,
                Durum = KiralamaDurum.Aktif,
                Notlar = notlar?.Trim()
            };

            _kiralamaRepo.Add(kiralama);

            arac.Durum = AracDurum.Kirada;
            _aracRepo.Update(arac);
        }

        public void AraciTeslimAl(int kiralamaId)
        {
            var kiralama = _kiralamaRepo.GetById(kiralamaId)
                ?? throw new InvalidOperationException("Kiralama kaydı bulunamadı.");

            if (kiralama.Durum != KiralamaDurum.Aktif)
                throw new InvalidOperationException("Yalnızca aktif kiralamalar teslim alınabilir.");

            kiralama.Durum = KiralamaDurum.Tamamlandi;
            kiralama.TeslimTarihi = DateTime.Now;
            _kiralamaRepo.Update(kiralama);

            var arac = _aracRepo.GetById(kiralama.AracId);
            if (arac != null)
            {
                arac.Durum = AracDurum.Musait;
                _aracRepo.Update(arac);
            }
        }

        public void IptalEt(int kiralamaId)
        {
            var kiralama = _kiralamaRepo.GetById(kiralamaId)
                ?? throw new InvalidOperationException("Kiralama kaydı bulunamadı.");

            if (kiralama.Durum != KiralamaDurum.Aktif)
                throw new InvalidOperationException("Yalnızca aktif kiralamalar iptal edilebilir.");

            kiralama.Durum = KiralamaDurum.Iptal;
            _kiralamaRepo.Update(kiralama);

            var arac = _aracRepo.GetById(kiralama.AracId);
            if (arac != null)
            {
                arac.Durum = AracDurum.Musait;
                _aracRepo.Update(arac);
            }
        }
    }
}
