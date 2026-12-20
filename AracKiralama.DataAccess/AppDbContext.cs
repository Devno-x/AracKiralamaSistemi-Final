using AracKiralama.Entities;
using Microsoft.EntityFrameworkCore;

namespace AracKiralama.DataAccess
{
    public class AppDbContext : DbContext
    {
        public DbSet<Kategori> Kategoriler { get; set; }
        public DbSet<Arac> Araclar { get; set; }
        public DbSet<Musteri> Musteriler { get; set; }
        public DbSet<Kiralama> Kiralamalar { get; set; }
        public DbSet<BakimKaydi> BakimKayitlari { get; set; }

        public AppDbContext()
        {
        }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    @"Server=(localdb)\MSSQLLocalDB;Database=AracKiralamaDb;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Kategori>(entity =>
            {
                entity.Property(k => k.Ad).HasMaxLength(60).IsRequired();
                entity.Property(k => k.Aciklama).HasMaxLength(250);
            });

            modelBuilder.Entity<Arac>(entity =>
            {
                entity.Property(a => a.Plaka).HasMaxLength(20).IsRequired();
                entity.HasIndex(a => a.Plaka).IsUnique();
                entity.Property(a => a.Marka).HasMaxLength(50).IsRequired();
                entity.Property(a => a.Model).HasMaxLength(50).IsRequired();
                entity.Property(a => a.Renk).HasMaxLength(30);
                entity.Property(a => a.YakitTuru).HasMaxLength(30);
                entity.Property(a => a.VitesTuru).HasMaxLength(30);
                entity.Property(a => a.GunlukUcret).HasPrecision(18, 2);

                entity.HasOne(a => a.Kategori)
                      .WithMany(k => k.Araclar)
                      .HasForeignKey(a => a.KategoriId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Musteri>(entity =>
            {
                entity.Property(m => m.Ad).HasMaxLength(60).IsRequired();
                entity.Property(m => m.Soyad).HasMaxLength(60).IsRequired();
                entity.Property(m => m.TcKimlikNo).HasMaxLength(11).IsRequired();
                entity.HasIndex(m => m.TcKimlikNo).IsUnique();
                entity.Property(m => m.Telefon).HasMaxLength(20).IsRequired();
                entity.Property(m => m.Eposta).HasMaxLength(100);
                entity.Property(m => m.EhliyetNo).HasMaxLength(30).IsRequired();
                entity.Property(m => m.Adres).HasMaxLength(250);
            });

            modelBuilder.Entity<Kiralama>(entity =>
            {
                entity.Property(k => k.GunlukUcret).HasPrecision(18, 2);
                entity.Property(k => k.ToplamTutar).HasPrecision(18, 2);
                entity.Property(k => k.Notlar).HasMaxLength(300);

                entity.HasOne(k => k.Arac)
                      .WithMany(a => a.Kiralamalar)
                      .HasForeignKey(k => k.AracId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(k => k.Musteri)
                      .WithMany(m => m.Kiralamalar)
                      .HasForeignKey(k => k.MusteriId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<BakimKaydi>(entity =>
            {
                entity.Property(b => b.Aciklama).HasMaxLength(300).IsRequired();
                entity.Property(b => b.ServisAdi).HasMaxLength(100).IsRequired();
                entity.Property(b => b.Maliyet).HasPrecision(18, 2);

                entity.HasOne(b => b.Arac)
                      .WithMany(a => a.BakimKayitlari)
                      .HasForeignKey(b => b.AracId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
