using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;

namespace VetKlinik.Services
{
    /// <summary>
    /// Veteriner işlemlerini tek bir yerde toplayan servis katmanı.
    /// İleride MVC, REST API ve MCP araçları aynı iş kurallarını buradan çağıracaktır.
    /// </summary>
    public class VeterinerServisi : VeterinerServisiArayuz
    {
        // Veritabanı erişimi Dependency Injection (DI) ile constructor üzerinden alınır.
        private readonly ApplicationDbContext _db;

        public VeterinerServisi(ApplicationDbContext db)
        {
            _db = db;
        }

        // Tüm veterinerleri verebildikleri hizmetlerle birlikte getirir.
        public List<Veteriner> TumunuGetir()
        {
            // Include(): N-N ilişkideki Hizmetler tablosunu tek SQL sorgusunda (JOIN) dahil eder.
            return _db.Veterinerler
                .Include(v => v.Hizmetler)
                .OrderBy(v => v.AdSoyad)
                .ToList();
        }

        // Id'ye göre tek bir veterineri ve hizmetlerini getirir.
        // Arayüzdeki (VeterinerServisiArayuz) imza ile birebir aynı olmalı.
        public Veteriner? IdIleGetir(int id)
        {
            return _db.Veterinerler
                .Include(v => v.Hizmetler)
                .FirstOrDefault(v => v.Id == id);
        }
    }
}