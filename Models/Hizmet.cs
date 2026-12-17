using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Models
{
    /// <summary>
    /// Kliniğin sunduğu hizmetleri (Muayene, Aşı, Kısırlaştırma vb.) temsil eden tablo.
    /// </summary>
    public class Hizmet
    {
        // Primary Key (Birincil Anahtar): EF Core 'Id' adını görünce otomatik olarak
        // veritabanında otomatik artan (AUTOINCREMENT) birincil anahtar yapar.
        public int Id { get; set; }

        // [Required]: Hem sunucu doğrulamasında hem de veritabanında NOT NULL kısıtı üretir.
        // [StringLength]: Veritabanında metin sütununun maksimum uzunluğunu sınırlar.
        [Required(ErrorMessage = "Hizmet adı zorunludur.")]
        [StringLength(100, ErrorMessage = "Hizmet adı en fazla 100 karakter olabilir.")]
        [Display(Name = "Hizmet Adı")]
        public string Ad { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Açıklama")]
        public string? Aciklama { get; set; }

        // Hizmet süresi randevu çakışma hesabında kullanılacak (dakika cinsinden).
        [Range(10, 240, ErrorMessage = "Süre 10 ile 240 dakika arasında olmalıdır.")]
        [Display(Name = "Süre (Dakika)")]
        public int SureDakika { get; set; } = 30;

        [Range(0, 100000, ErrorMessage = "Ücret geçerli bir tutar olmalıdır.")]
        [Display(Name = "Ücret (₺)")]
        public decimal Ucret { get; set; }

        // Navigation Property (Tabloda sütun değildir):
        // Bu hizmetten oluşturulmuş tüm randevuları temsil eder (1-N ilişki).
        public List<Randevu> Randevular { get; set; } = new();

        // Çoka-çok (N-N) ilişki: Bu hizmeti verebilen veteriner hekimler.
        public List<Veteriner> Veterinerler { get; set; } = new();
    }
}