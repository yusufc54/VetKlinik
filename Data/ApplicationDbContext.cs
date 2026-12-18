using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Models;

namespace VetKlinik.Data
{
    /// <summary>
    /// IdentityDbContext<IdentityUser>, hem ASP.NET Core Identity tablolarını
    /// (kullanıcılar, roller, yetkiler) hem de kliniğin kendi tablolarını tek veritabanında yönetir.
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // Veritabanı tabloları
        public DbSet<Hizmet> Hizmetler => Set<Hizmet>();
        public DbSet<Veteriner> Veterinerler => Set<Veteriner>();
        public DbSet<Pet> Petler => Set<Pet>();
        public DbSet<AsiKaydi> AsiKayitlari => Set<AsiKaydi>();
        public DbSet<Randevu> Randevular => Set<Randevu>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // KRİTİK: Identity tablolarının birincil anahtarları burada tanımlanır.
            base.OnModelCreating(modelBuilder);

            // --- İLİŞKİLER VE SİLME KISITLARI (Fluent API) ---

            // Veteriner <-> Hizmet (Çoka-Çok / N-N ilişki ara tablosu)
            modelBuilder.Entity<Veteriner>()
                .HasMany(v => v.Hizmetler)
                .WithMany(h => h.Veterinerler)
                .UsingEntity(j => j.ToTable("VeterinerHizmetler"));

            // Aşı Kaydı -> Pet (1-N): Hayvan silinirse aşı kayıtları da silinir (CASCADE)
            modelBuilder.Entity<AsiKaydi>()
                .HasOne(a => a.Pet)
                .WithMany(p => p.AsiKayitlari)
                .HasForeignKey(a => a.PetId)
                .OnDelete(DeleteBehavior.Cascade);

            // Randevu -> Pet (1-N): Hayvan silinirse randevuları da silinir (CASCADE)
            modelBuilder.Entity<Randevu>()
                .HasOne(r => r.Pet)
                .WithMany(p => p.Randevular)
                .HasForeignKey(r => r.PetId)
                .OnDelete(DeleteBehavior.Cascade);

            // Randevu -> Hizmet (1-N): Randevusu olan hizmet silinemez (RESTRICT)
            modelBuilder.Entity<Randevu>()
                .HasOne(r => r.Hizmet)
                .WithMany(h => h.Randevular)
                .HasForeignKey(r => r.HizmetId)
                .OnDelete(DeleteBehavior.Restrict);

            // Randevu -> Veteriner (1-N): Randevusu olan veteriner silinemez (RESTRICT)
            modelBuilder.Entity<Randevu>()
                .HasOne(r => r.Veteriner)
                .WithMany(v => v.Randevular)
                .HasForeignKey(r => r.VeterinerId)
                .OnDelete(DeleteBehavior.Restrict);

            // --- BAŞLANGIÇ VERİLERİ (Seed Data) ---

            modelBuilder.Entity<Hizmet>().HasData(
                new Hizmet { Id = 1, Ad = "Genel Muayene", Aciklama = "Klinik kontrol ve muayene", SureDakika = 30, Ucret = 600.0m },
                new Hizmet { Id = 2, Ad = "Aşı Uygulaması", Aciklama = "Rutin koruyucu aşılama", SureDakika = 20, Ucret = 450.0m },
                new Hizmet { Id = 3, Ad = "Diş Temizliği", Aciklama = "Ultrasonik diş taşı temizliği", SureDakika = 60, Ucret = 1800.0m },
                new Hizmet { Id = 4, Ad = "Tıraş ve Bakım", Aciklama = "Tüy kesimi ve tırnak bakımı", SureDakika = 45, Ucret = 750.0m }
            );

            modelBuilder.Entity<Pet>().HasData(
                new Pet { Id = 1, Ad = "Pamuk", Tur = "Kedi", Irk = "Scottish Fold", DogumTarihi = new DateTime(2023, 5, 10), Kilo = 4.2 },
                new Pet { Id = 2, Ad = "Karabaş", Tur = "Köpek", Irk = "Golden Retriever", DogumTarihi = new DateTime(2022, 3, 15), Kilo = 28.5 }
            );

            modelBuilder.Entity<Veteriner>().HasData(
                new Veteriner { Id = 1, AdSoyad = "Dr. Ahmet Yılmaz", UzmanlikAlani = "Küçük Hayvan", BaslangicSaati = new TimeSpan(9, 0, 0), BitisSaati = new TimeSpan(17, 0, 0) },
                new Veteriner { Id = 2, AdSoyad = "Dr. Zeynep Kaya", UzmanlikAlani = "Cerrahi ve Dermatoloji", BaslangicSaati = new TimeSpan(10, 0, 0), BitisSaati = new TimeSpan(18, 0, 0) }
            );

            modelBuilder.Entity<AsiKaydi>().HasData(
                new AsiKaydi { Id = 1, PetId = 1, AsiAdi = "Kuduz Aşısı", UygulamaTarihi = new DateTime(2026, 1, 15), SonrakiTarih = new DateTime(2027, 1, 15) },
                new AsiKaydi { Id = 2, PetId = 1, AsiAdi = "Karma Aşı", UygulamaTarihi = new DateTime(2026, 6, 10), SonrakiTarih = new DateTime(2027, 6, 10) }
            );
        }
    }
}