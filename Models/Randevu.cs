using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Models
{
    /// <summary>
    /// Randevu durumlarını metin hatasına karşı sabit bir enum ile tanımlıyoruz.
    /// </summary>
    public enum RandevuDurumu
    {
        Bekliyor = 0,
        Onaylandi = 1,
        Reddedildi = 2,
        Tamamlandi = 3
    }

    /// <summary>
    /// Hayvan sahiplerinin aldığı randevuları ve randevu anındaki hizmet detaylarını tutar.
    /// </summary>
    public class Randevu
    {
        public int Id { get; set; }

        // --- İlişki 1: Evcil Hayvan (Foreign Key + Navigation) ---
        [Required]
        public int PetId { get; set; }
        public Pet? Pet { get; set; }

        // --- İlişki 2: Hizmet (Foreign Key + Navigation) ---
        [Required]
        public int HizmetId { get; set; }
        public Hizmet? Hizmet { get; set; }

        // --- İlişki 3: Veteriner Hekim (Foreign Key + Navigation) ---
        [Required]
        public int VeterinerId { get; set; }
        public Veteriner? Veteriner { get; set; }

        // Randevunun başlangıç tarih ve saati.
        [Required]
        [Display(Name = "Randevu Tarih / Saat")]
        public DateTime RandevuTarihi { get; set; }

        // Randevu oluşturulduğu andaki süre ve ücret kopyalanarak saklanır.
        // Böylece ileride hizmet fiyatı değişse bile eski randevuların tutarı bozulmaz.
        public int SureDakika { get; set; }
        public decimal Ucret { get; set; }

        // Yeni randevular her zaman 'Bekliyor' durumunda oluşur.
        public RandevuDurumu Durum { get; set; } = RandevuDurumu.Bekliyor;

        // Tamamlanan randevular için veteriner hekimin gireceği muayene notu.
        [StringLength(1000)]
        [Display(Name = "Muayene Notu")]
        public string? MuayeneNotu { get; set; }
    }
}