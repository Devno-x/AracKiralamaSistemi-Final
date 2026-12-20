using AracKiralama.Entities;
using Microsoft.EntityFrameworkCore;

namespace AracKiralama.DataAccess
{
    public class AracRepository : Repository<Arac>
    {
        public AracRepository(AppDbContext context) : base(context)
        {
        }

        public List<Arac> GetirKategorilerle()
        {
            return _context.Araclar
                .Include(a => a.Kategori)
                .OrderByDescending(a => a.Id)
                .ToList();
        }

        public bool PlakaVarMi(string plaka, int? haricId = null)
        {
            var temizPlaka = plaka.Trim().ToUpperInvariant();
            return _context.Araclar.Any(a =>
                a.Plaka.ToUpper() == temizPlaka && (!haricId.HasValue || a.Id != haricId.Value));
        }
    }

    public class KiralamaRepository : Repository<Kiralama>
    {
        public KiralamaRepository(AppDbContext context) : base(context)
        {
        }

        public List<Kiralama> GetirDetayli()
        {
            return _context.Kiralamalar
                .Include(k => k.Arac)
                .Include(k => k.Musteri)
                .OrderByDescending(k => k.Id)
                .ToList();
        }
    }

    public class BakimRepository : Repository<BakimKaydi>
    {
        public BakimRepository(AppDbContext context) : base(context)
        {
        }

        public List<BakimKaydi> GetirAraclarla()
        {
            return _context.BakimKayitlari
                .Include(b => b.Arac)
                .OrderByDescending(b => b.BakimTarihi)
                .ToList();
        }
    }
}
