using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Models
{
    /// <summary>
    /// Hayvan sahiplerinin kaydettiği evcil hayvanların bilgilerini tutan tablo.
    /// </summary>
    public class Pet
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Evcil hayvan adı zorunludur.")]
        [StringLength(80)]
        [Display(Name = "Hayvan Adı")]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tür zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Tür")]
        public string Tur { get; set; } = string.Empty; // Örn: Kedi, Köpek, Kuş

        [StringLength(80)]
        [Display(Name = "Irk")]
        public string? Irk { get; set; }

        [Display(Name = "Doğum Tarihi")]
        [DataType(DataType.Date)]
        public DateTime? DogumTarihi { get; set; }

        [Range(0.1, 200, ErrorMessage = "Kilo 0.1 ile 200 kg arasında olmalıdır.")]
        [Display(Name = "Kilo (kg)")]
        public double? Kilo { get; set; }

        // İsteğe bağlı fotoğraf dosya yolu (wwwroot/uploads/... altında saklanabilir).
        public string? FotografYolu { get; set; }

        // IDOR güvenliği ve sahiplik için: Hayvanın sahibi olan üyenin Identity User Id'si.
        // Sorgularda her zaman (p => p.SahipId == girisYapanKullaniciId) şeklinde filtrelenir.
        public string? SahipId { get; set; }

        // Navigation Property: Bir hayvanın birden fazla aşı kaydı olabilir (1-N).
        public List<AsiKaydi> AsiKayitlari { get; set; } = new();

        // Navigation Property: Bir hayvanın birden fazla randevusu olabilir (1-N).
        public List<Randevu> Randevular { get; set; } = new();
    }
}