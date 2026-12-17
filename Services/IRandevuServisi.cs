using VetKlinik.Models;

namespace VetKlinik.Services
{
    /// <summary>
    /// Randevu iş kurallarının sözleşmesi.
    /// MVC Controller, REST API ve MCP araçları bu arayüz üzerinden aynı iş kurallarını kullanır.
    /// </summary>
    public interface IRandevuServisi
    {
        // Belirli bir hizmet ve tarihte, hekimin çalışma saatlerine ve mevcut randevulara göre boş saatleri döndürür.
        Task<List<(int VeterinerId, string VeterinerAdi, DateTime Baslangic)>> UygunSaatleriGetirAsync(int hizmetId, DateTime tarih);

        // Yeni randevuyu 'Bekliyor' durumunda oluşturur; çakışma veya mesai dışı durum varsa hata mesajı döndürür.
        Task<(bool Basarili, string Mesaj, Randevu? Randevu)> RandevuOlusturAsync(
            int petId,
            int hizmetId,
            int veterinerId,
            DateTime baslangic);
    }
}