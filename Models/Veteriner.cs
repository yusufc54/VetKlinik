using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Models
{
    /// <summary>
    /// Klinikte görev yapan veteriner hekimlerin bilgilerini ve müsaitlik saatlerini tutar.
    /// </summary>
    public class Veteriner
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad soyad zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Ad Soyad")]
        public string AdSoyad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Uzmanlık alanı zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Uzmanlık Alanı")]
        public string UzmanlikAlani { get; set; } = string.Empty; // Örn: Küçük Hayvan, Cerrahi, Egzotik

        // Veterinerin günlük çalışma başlangıç ve bitiş saatleri (müsaitlik hesabı için).
        [Display(Name = "Çalışma Başlangıç")]
        public TimeSpan BaslangicSaati { get; set; } = new TimeSpan(9, 0, 0);

        [Display(Name = "Çalışma Bitiş")]
        public TimeSpan BitisSaati { get; set; } = new TimeSpan(18, 0, 0);

        // Identity eklendiğinde hekimi kendi kullanıcı hesabıyla eşleştirmek için tutulur.
        // Kendi randevularını onaylama/reddetme ve muayene notu girme kontrolü bununla yapılır.
        public string? KullaniciId { get; set; }

        // Navigation Property: Hekimin randevuları (1-N).
        public List<Randevu> Randevular { get; set; } = new();

        // Navigation Property: Hekimin verebildiği hizmetler (N-N).
        public List<Hizmet> Hizmetler { get; set; } = new();
    }
}