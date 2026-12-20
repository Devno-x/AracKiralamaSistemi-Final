using AracKiralama.DataAccess;
using AracKiralama.Entities;

namespace AracKiralama.Business
{
    public class KategoriService
    {
        private readonly IRepository<Kategori> _kategoriRepo;

        public KategoriService(AppDbContext context)
        {
            _kategoriRepo = new Repository<Kategori>(context);
        }

        public List<Kategori> TumunuGetir() => _kategoriRepo.GetAll().OrderBy(k => k.Ad).ToList();

        public void Ekle(Kategori kategori)
        {
            if (string.IsNullOrWhiteSpace(kategori.Ad))
                throw new ArgumentException("Kategori adı boş bırakılamaz.");

            _kategoriRepo.Add(kategori);
        }

        public void Guncelle(Kategori kategori)
        {
            if (string.IsNullOrWhiteSpace(kategori.Ad))
                throw new ArgumentException("Kategori adı boş bırakılamaz.");

            _kategoriRepo.Update(kategori);
        }

        public void Sil(int id)
        {
            var kayit = _kategoriRepo.GetById(id)
                ?? throw new InvalidOperationException("Silinecek kategori bulunamadı.");
            _kategoriRepo.Delete(kayit);
        }
    }
}
